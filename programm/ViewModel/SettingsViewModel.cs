using Conda_Assistant.Model;
using Conda_Assistant.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Conda_Assistant.ViewModel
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
