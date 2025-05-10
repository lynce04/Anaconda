using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Conda_Assistant.Model.Enums;

namespace Conda_Assistant.Model
{
    internal class Message
    {
        public int MessageId { get; set; }
        public string Content { get; set; }
        public MessageAuthor Author { get; set; }
    }
}
