using Conda_AI.Service;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Conda_AI.Model;
using System.Windows.Input;
using Conda_AI.Service.ApiService;

namespace Conda_AI.ViewModel
{
    public class ChatViewModel : BaseViewModel
    {
        private TaskService _taskService;
        private ChatService _chatService;
        private AiApiService _aiService;
        public ObservableCollection<Message> Messages;

        public ICommand ProcessAiCommand(string userInput)
        {
            return null;
        }

        public ICommand SendMessageCommand(string content)
        {
            return null;
        }
    }
}
