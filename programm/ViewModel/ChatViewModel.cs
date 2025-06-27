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
using CommunityToolkit.Mvvm.ComponentModel;

namespace Conda_AI.ViewModel
{
    public partial class ChatViewModel : BaseViewModel
    {
        private TaskService _taskService;
        private ChatService _chatService;
        private AiApiService _aiService;
        private string _currentMessage;
        public string WelcomeText { get; set; }

        public ChatViewModel(UserService userService)
        {
            WelcomeText = $"Hallo {userService.GetUser().Name}";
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
        
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(isWelcomeTextNotVisible))]
        private bool _isWelcomeTextVisible = true;

        public bool isWelcomeTextNotVisible => !IsWelcomeTextVisible;

        public ObservableCollection<Message> Messages { get; set; } =
        [
            new() { Content = "Hello, how can I assist you today?", Author = MessageAuthor.AI },
            new() { Content = "I need help with my project.", Author = MessageAuthor.User },
            new() { Content = "Sure, what specific help do you need?", Author = MessageAuthor.AI },
            new() { Content = "I am having trouble with the implementation.", Author = MessageAuthor.User },
            new() { Content = "Let's break it down step by step.", Author = MessageAuthor.AI },
            new() { Content = "That sounds good, where should I start?", Author = MessageAuthor.User },
        ];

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

            // Simulate AI response (replace with actual API call later)
            await Task.Delay(1000); // Simulate processing time

            var aiResponse = new Message
            {
                Content = "This is a simulated AI response to: " + content,
                Author = MessageAuthor.AI
            };
            Messages.Add(aiResponse);
        });

        private async Task ProcessAiResponse(string userInput)
        {
            // TODO: Implement actual AI API call
            // For now, just a placeholder
            await Task.Delay(500);
            return;
        }
    }
}
