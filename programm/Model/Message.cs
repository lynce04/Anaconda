using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Conda_AI.Model.Enums;
using SQLite;

namespace Conda_AI.Model
{
    [Table("Message")]
    public class Message: IIdentifiableModel
    {
        [PrimaryKey, AutoIncrement]
        public int MessageId { get; set; }
        [NotNull]
        public string Content { get; set; }
        [NotNull]
        public MessageAuthor Author { get; set; }

        public int GetIdentifier() => MessageId;
    }
}
