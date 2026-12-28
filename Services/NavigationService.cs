using System;
using System.Collections.Generic;
using System.Text;
using WpfNavigation.Stores;
using WpfNavigation.ViewModels;

namespace WpfNavigation.Services
{
    public class NavigationService
    {
        private readonly NavigationStore _navigationStore;

        public NavigationService(NavigationStore navigationStore)
        {
            _navigationStore = navigationStore;
        }

        public void NavigateTo<TViewModel>()
            where TViewModel : ViewModelBase, new()
        {
            _navigationStore.CurrentViewModel = new TViewModel();
        }
    }
}
