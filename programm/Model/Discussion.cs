using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SQLite;

namespace Conda_AI.Model
{
    [Table("Discussion")]
    public class Discussion
    {
        [PrimaryKey, AutoIncrement]
        public int DiscussionId { get; set; }

        [NotNull]
        public string Title { get; set; }

        public string Description { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Ignore]
        public ObservableCollection<Message> Messages { get; set; } = new ObservableCollection<Message>();
    }
}
