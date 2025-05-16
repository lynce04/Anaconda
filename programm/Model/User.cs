using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Conda_AI.Model
{
    internal class User
    {
        public string Name { get; set; }
        public UserPreferences Preferences { get; set; }
        public List<ExternalAccount> ExternalAccounts { get; set; }
    }
}
