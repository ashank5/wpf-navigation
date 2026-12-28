using System;
using System.Collections.Generic;
using System.Text;
using WpfNavigation.ViewModels;

namespace WpfNavigation.Stores
{
    public class NavigationStore : ViewModelBase
    {
        private ViewModelBase _currentViewModel;
        public ViewModelBase CurrentViewModel
        {
            get => _currentViewModel;
            set
            {
                _currentViewModel = value;
                OnPropertyChanged();
            }
        }
    }
}
