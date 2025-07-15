using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Conda_AI.ViewModel.Messages
{
    //wird verschickt wenn sich der Status einer Task ändert
    public record TaskStatusChangedMessage(int TaskId);
    //internal class TaskStatusChangedMessage
    //{
    //}
}
