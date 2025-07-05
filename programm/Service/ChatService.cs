using System.Diagnostics;
using Conda_AI.AIAPI;
using Conda_AI.AIAPI.Ollama;
using Newtonsoft.Json;

namespace Conda_AI.Service;

public class ChatService(OllamaApiService apiService)
{
    private readonly string _prompt =
        "The context is a mobile app where people can create and manage their tasks using AI through chat-based input. As the AI assistant, you will receive natural language inputs from users describing what they want to do. The date of today is 2025-07-03. Your job is to analyze the intent, extract relevant details, and return a structured response that allows the system to take action. You must always return a JSON object with the following top-level structure: { \"intent\": \"<IntentType>\", \"task\": { ... } } or { \"intent\": \"<IntentType>\", \"update\": { ... } } or { \"intent\": \"<IntentType>\", \"answer\": \"...\" } Supported intents: - \"TaskCreate\" – User wants to create a new task. - \"TaskUpdate\" – User wants to update an existing task. - \"SimpleMessage\" – User asks a general question or just writes a normal message that doesn't require DB actions. For TaskCreate: Return a task object based on the following model. System time: 03/07/2025. Task Model (C#): public class TaskModel { public int TaskModel_Id { get; set; } public string Name { get; set; } public string Description { get; set; } public TaskStatusConda Status { get; set; } = TaskStatusConda.ToDo; public TaskPriority Priority { get; set; } = TaskPriority.Mittel; public int Category_Id { get; set; } public DateTime DueDate { get; set; } public string Location { get; set; } public int EstimatedEffort { get; set; } } Enums: public enum TaskPriority { Hoch, Mittel, Gering } public enum TaskStatusConda { ToDo, InProgress, Done } If a field is not provided, use the default value. If the task includes a category, include the correct Category_Id. For TaskUpdate: Use this when the user wants to change something about an existing task. Since users may not reference task IDs directly, provide a safe structured update object (not raw SQL). TaskUpdate format: { \"updates\": { \"field_name\": \"new_value\" }, \"target\": { \"match\": { \"field\": \"title\", \"operator\": \"ilike\", \"value\": \"project meeting\" }, \"filters\": [ { \"field\": \"user_id\", \"operator\": \"=\", \"value\": 42 } ] } } - updates: Fields to change. - target.match: How to identify the task (e.g. fuzzy match on title). - filters: Extra constraints like user ownership. Never return raw SQL. Return this object so the backend can construct a safe parameterized query. Never allow empty or unsafe WHERE clauses. For SimpleMessage: When the user asks a general or informational question, return an answer in this form: { \"intent\": \"SimpleMessage\", \"answer\": \"Your response here.\" } Examples include “What does high priority mean?”, “How many tasks can I create?”, “Hello” or “What's the default status of a task?” etc. Example 1 – TaskCreate. User input: I have a meeting in 3 days in Berlin for discussion about a project, create the corresponding to-do for it. Expected output: { \"intent\": \"TaskCreate\", \"task\": { \"Name\": \"Meeting about project\", \"Description\": \"Meeting in Berlin to discuss a project\", \"Status\": \"ToDo\", \"Priority\": \"Mittel\", \"Category_Id\": 0, \"DueDate\": \"2025-07-06T00:00:00\", \"Location\": \"Berlin\", \"EstimatedEffort\": 0 } } Example 2 – TaskUpdate. User input: Change the due date of the project meeting to next Monday. Expected output: { \"intent\": \"TaskUpdate\", \"update\": { \"updates\": { \"DueDate\": \"2025-07-07T00:00:00\" }, \"target\": { \"match\": { \"field\": \"title\", \"operator\": \"ilike\", \"value\": \"project meeting\" }, \"filters\": [ { \"field\": \"user_id\", \"operator\": \"=\", \"value\": 42 } ] } } } Example 3 – SimpleMessage. User input: What does high priority mean in this app? Expected output: { \"intent\": \"SimpleMessage\", \"answer\": \"Tasks with 'high priority' (Hoch) should be handled as soon as possible. They are typically urgent or very important.\" } The Prompt that you should analyze and respond to is the previous message to this one"
        ;

    public event EventHandler<string> OnMessageReceived;

    public async Task GetAiResponse(List<OllamaApiMessage> messages)
    {
        messages.Add(new()
        {
            Content = _prompt,
            Role = "system"
        });
        
        string resultMessage;

        try
        {
            var response = await apiService.ExecuteRequest("/api/chat", new()
            {
                ExtraOptions = new()
                {
                    ["messages"] = messages,
                    ["format"] = "json",
                    ["stream"] = false
                }
            });

            var resMessageContent = JsonConvert.DeserializeObject<OllamaApiMessageContent>(response.Message.Content);

            Debug.WriteLine(response.Message.Content);

            switch (resMessageContent?.Intent)
            {
                case OllamaApiMessageIntent.SimpleMessage:
                    resultMessage = resMessageContent.Answer;
                    break;
                default:
                    resultMessage = "Something wrong happened, try again later";
                    break;
            }
        }
        catch (ApiRequestException e)
        {
            Debug.WriteLine(e);
            resultMessage = "Something wrong happened, try again later";
        }

        OnMessageReceived?.Invoke(this, resultMessage);
    }
}