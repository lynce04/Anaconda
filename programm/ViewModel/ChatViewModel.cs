using Conda_AI.Service;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Conda_AI.Model;
using System.Windows.Input;
using Conda_AI.Model.Enums;
using System.ComponentModel;
using System.Text.Json;
using CommunityToolkit.Mvvm.ComponentModel;
using Conda_AI.AIAPI.Ollama;

namespace Conda_AI.ViewModel;

public partial class ChatViewModel : BaseViewModel
{
    private string _currentMessage;
    public string WelcomeText { get; set; }

    private readonly ChatService _chatService;

    public ChatViewModel(UserService userService, ChatService chatService)
    {
        WelcomeText = $"Hallo {userService.GetUser().Name}";
        _chatService = chatService;
        _chatService.OnMessageReceived += (_, message) =>
        {
            var aiMessage = new Message
            {
                Content = message,
                Author = MessageAuthor.AI
            };
            Messages.Add(aiMessage);
            IsBusy = false;
        };
    }

    public string CurrentMessage
    {
        get => _currentMessage;
        set
        {
            if (_currentMessage != value)
            {
                _currentMessage = value;
                OnPropertyChanged(nameof(CurrentMessage));
            }
        }
    }

    [ObservableProperty] [NotifyPropertyChangedFor(nameof(isWelcomeTextNotVisible))]
    private bool _isWelcomeTextVisible = true;

    public bool isWelcomeTextNotVisible => !IsWelcomeTextVisible;

    private ObservableCollection<Message> _messages = new();

    public ObservableCollection<Message> Messages
    {
        get => _messages;
        set
        {
            _messages = value;
            OnPropertyChanged(nameof(Messages));
        }
    }

    public ICommand SendMessageCommand => new Command<string>(async (content) =>
    {
        IsWelcomeTextVisible = false;

        if (string.IsNullOrWhiteSpace(content))
            return;

        // Add user message
        var userMessage = new Message
        {
            Content = content,
            Author = MessageAuthor.User
        };
        Messages.Add(userMessage);

        // Clear the input field
        CurrentMessage = string.Empty;
        await ProcessAiResponse();
    });

    private async Task ProcessAiResponse()
    {
        IsBusy = true;

        await _chatService.GetAiResponse(Messages.Select(m => new OllamaApiMessage
            {
                Role = m.Author == MessageAuthor.User ? "user" : "assistant",
                Content = m.Content
            }).ToList()
        );
    }
}