using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Conda_AI.ViewModel
{
    public abstract class BaseViewModel : ObservableObject
    {
        private bool isBusy;
        public bool IsBusy
        {
            get => isBusy;
            // only activates PropertyChanged if value differs from previous value
            set => SetProperty(ref isBusy, value);
        }
    }
}
