using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Conda_AI.Model
{
    [Table(name: "User")]
    public class User
    {
        [NotNull]
        public string Name { get; set; }
        [NotNull]
        public string Preferences { get; set; } = "{}"; // Default to an empty JSON object
        [Ignore]
        public List<ExternalAccount> ExternalAccounts { get; set; }
    }
}
