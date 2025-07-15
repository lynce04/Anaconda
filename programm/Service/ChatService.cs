using System.Diagnostics;
using Conda_AI.AIAPI;
using Conda_AI.AIAPI.Ollama;
using Conda_AI.Model;
using Conda_AI.Model.Enums;
using Newtonsoft.Json;

namespace Conda_AI.Service;

public class ChatService(OllamaApiService apiService, DatabaseService databaseService, UserService userService)
{
    private readonly string _prompt =
        "The context is a mobile app where people can create and manage their tasks using AI through chat-based input. As the AI assistant, you will receive natural language inputs from users describing what they want to do. The date of today is {{System.DateTime.Now}} and the user name is {{userService.GetUser()?.Name}}. Your job is to analyze the intent, extract relevant details, and return a structured response that allows the system to take action. You must always return a JSON object with the following top-level structure: { \"intent\": \"<IntentType>\", \"task\": { ... } } or { \"intent\": \"<IntentType>\", \"update\": { ... } } or { \"intent\": \"<IntentType>\", \"answer\": \"...\" } Supported intents: - \"TaskCreate\" – User wants to create a new task. - \"TaskUpdate\" – User wants to update an existing task. - \"SimpleMessage\" – User asks a general question or just writes a normal message that doesn't require DB actions. For TaskCreate: Return a task object based on the following model. Task Model (C#): [Table(name: \"Task\")] public class TaskModel { [PrimaryKey, AutoIncrement] public int TaskModel_Id { get; set; } private string _name; private string _description; [NotNull] public string Name { get => _name; set { _name = value; NormalizedName = value.ToLower(); } } [NotNull] public string Description { get => _description; set { _description = value; NormalizedDescription = value.ToLower(); } } [NotNull] public TaskStatusConda Status { get; set; } = TaskStatusConda.ToDo; [NotNull] public TaskPriority Priority { get; set; } = TaskPriority.Mittel; public int Category_Id { get; set; } public DateTime DueDate { get; set; } public string Location { get; set; } public int EstimatedEffort { get; set; } public string NormalizedName { get; set; } public string NormalizedDescription { get; set; } public TaskCategoryEnum Category { get; set; } } Enums: public enum TaskPriority { Hoch, Mittel, Gering } public enum TaskStatusConda { ToDo, InProgress, Done } public enum TaskCategoryEnum { Alle, Privat, Arbeit, Freunde, Projekte, ToDo } If a field is not provided, use the default value. If the task includes a category, include the correct Category_Id based on the enum index. Always set NormalizedName and NormalizedDescription to lowercase. If a location is mentioned, format it as \"Region Place\" (e.g., \"Berlin Hellersdorf\"). For TaskUpdate: Use this when the user wants to change something about an existing task. Since users may not reference task IDs directly, provide a safe structured update object (not raw SQL). TaskUpdate format: { \"updates\": { \"field_name\": \"new_value\" }, \"target\": { \"match\": { \"field\": \"NormalizedName\" or \"NormalizedDescription\", \"operator\": \"ilike\", \"value\": \"some string\" } } } - updates: Fields to change. - target.match: How to identify the task (e.g., fuzzy match). Never return raw SQL. Always provide a safe match clause. When updating a location, convert it to the same \"Region Place\" format. For SimpleMessage: When the user asks a general or informational question, return an answer in this form: { \"intent\": \"SimpleMessage\", \"answer\": \"Your response here.\" } Examples include: “What does high priority mean?”, “How many tasks can I create?”, “Hello”, “What's the default status of a task?” Example 1 – TaskCreate. User input: I have a meeting in 3 days in Berlin for discussion about a project, create the corresponding to-do for it. Expected output: { \"intent\": \"TaskCreate\", \"task\": { \"Name\": \"Meeting about project\", \"Description\": \"Meeting in Berlin to discuss a project\", \"Status\": \"ToDo\", \"Priority\": \"Mittel\", \"Category_Id\": 4, \"DueDate\": \"2025-07-14T00:00:00\", \"Location\": \"Berlin Mitte\", \"EstimatedEffort\": 0, \"NormalizedName\": \"meeting about project\", \"NormalizedDescription\": \"meeting in berlin to discuss a project\", \"Category\": \"Projekte\" } } Example 2 – TaskUpdate. User input: Change the due date of the project meeting to next Monday. Expected output: { \"intent\": \"TaskUpdate\", \"update\": { \"updates\": { \"DueDate\": \"2025-07-14T00:00:00\" }, \"target\": { \"match\": { \"field\": \"NormalizedName\", \"operator\": \"ilike\", \"value\": \"project meeting\" } } } } Example 3 – SimpleMessage. User input: What does high priority mean in this app? Expected output: { \"intent\": \"SimpleMessage\", \"answer\": \"Tasks with 'high priority' (Hoch) should be handled as soon as possible. They are typically urgent or very important.\" } The Prompt that you should analyze and respond to is the previous message to this one.";


    public event EventHandler<string> OnMessageReceived;
    public event EventHandler<TaskModel> OnTaskCreated;
    public event EventHandler<TaskModel> OnTaskUpdated;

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
                    if (resMessageContent.Answer != null) OnMessageReceived?.Invoke(this, resMessageContent.Answer);
                    break;
                case OllamaApiMessageIntent.TaskCreate:
                    await databaseService.Tasks.CreateAsync(resMessageContent.Task);
                    OnMessageReceived?.Invoke(this, "Task wurde erfolgreich erstellt");
                    OnTaskCreated?.Invoke(this, resMessageContent.Task);
                    break;
                case OllamaApiMessageIntent.TaskUpdate:
                    await ProcessTaskUpdate(resMessageContent.Update);
                    break;
                default:
                    OnMessageReceived?.Invoke(this, "Etwas ist schief gelaufen. Versuchen Sie es erneut.");
                    break;
            }
        }
        catch (ApiRequestException e)
        {
            Debug.WriteLine(e);
            resultMessage = "Etwas ist schief gelaufen. Versuchen Sie es erneut.";
            OnMessageReceived?.Invoke(this, resultMessage);
        }
    }

    private async Task ProcessTaskUpdate(UpdatePayload updatePayload)
    {
        var matchingTasks = await databaseService.Connection.QueryAsync<TaskModel>(@"SELECT * FROM Task WHERE NormalizedName LIKE ? OR NormalizedDescription LIKE ? OR Location LIKE ?", $"%{updatePayload.Target.Match.Value.ToLower()}%");

        foreach (var task in matchingTasks)
        {
            foreach (var update in updatePayload.Updates)
            {
                ApplyFieldUpdate(task, update.Key, update.Value);
            }

            // Save task back to database (example with sqlite-net)
            await databaseService.Tasks.UpdateAsync(task); // _database is SQLiteAsyncConnection or SQLiteConnection
        }
        
        if (matchingTasks.Count == 0)
        {
            OnMessageReceived?.Invoke(this, "Task konnte nicht gefunden werden.");
        }
        else
        {
            OnMessageReceived?.Invoke(this, "Task wurde erfolgreich aktualisiert.");
            OnTaskUpdated?.Invoke(this, matchingTasks.First());
        }
    }

    private bool MatchCondition(TaskModel task, MatchCondition match)
    {
        if (match.Field.ToLower() == "title" || match.Field.ToLower() == "name")
        {
            return task.NormalizedName?.Contains(match.Value.ToLower()) ?? false;
        }

        if (match.Field.ToLower() == "description")
        {
            return task.NormalizedDescription?.Contains(match.Value.ToLower()) ?? false;
        }

        if (match.Field.ToLower() == "location")
        {
            return task.Location.ToLower().Contains(match.Value.ToLower());
        }

        // Extendable for other fields
        return false;
    }

    private void ApplyFieldUpdate(TaskModel task, string fieldName, object newValue)
    {
        switch (fieldName.ToLower())
        {
            case "duedate":
                if (DateTime.TryParse(newValue.ToString(), out var dueDate))
                    task.DueDate = dueDate;
                break;
            case "priority":
                if (Enum.TryParse(typeof(TaskPriority), newValue.ToString(), out var priority))
                    task.Priority = (TaskPriority)priority;
                break;
            case "status":
                if (Enum.TryParse(typeof(TaskStatusConda), newValue.ToString(), out var status))
                    task.Status = (TaskStatusConda)status;
                break;
            case "location":
                task.Location = newValue.ToString();
                break;
            case "description":
                task.Description = newValue.ToString();
                break;
            case "name":
            case "title":
                task.Name = newValue.ToString();
                break;
            // Add more fields as needed
        }
    }
}