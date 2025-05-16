using Conda_AI.Model;
using Conda_AI.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Conda_AI.ViewModel
{
    internal class SettingsViewModel : BaseViewModel
    {
        private UserService _userService;
        public UserPreferences Preferences;

        public ICommand SavePreferencesCommand()
        {
            return null;
        }
    }
}
