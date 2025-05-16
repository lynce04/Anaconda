using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Conda_AI.Model.Enums;

namespace Conda_AI.Model
{
    internal class Message
    {
        public int MessageId { get; set; }
        public string Content { get; set; }
        public MessageAuthor Author { get; set; }
    }
}
