using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Windows;
using System.Windows.Input;
using System.Windows.Navigation;
using WpfNavigation.Commands;
using WpfNavigation.Services;
using WpfNavigation.Stores;

namespace WpfNavigation.ViewModels
{
    public class MainViewModel:ViewModelBase
    {
        private readonly NavigationStore _navigationStore;
        private readonly Services.NavigationService _navigationService;
        public ViewModelBase CurrentViewModel => _navigationStore.CurrentViewModel;
        public ICommand NavigateHomeCommand { get; }
        public ICommand NavigateReservationsCommand { get; }
        public ICommand NavigateSettingsCommand { get; }
        public MainViewModel(NavigationStore navigationStore, Services.NavigationService navigationService)
                {
                    _navigationStore =navigationStore;
                    _navigationService =navigationService;
            _navigationStore.PropertyChanged +=
                NavigationStore_PropertyChanged;
            System.Diagnostics.Debug.WriteLine(
    "MainViewModel subscribed to NavigationStore.PropertyChanged");
            NavigateHomeCommand = new RelayCommand(
                () => _navigationService.NavigateTo<HomeViewModel>());

            NavigateReservationsCommand = new RelayCommand(
                () => _navigationService.NavigateTo<ReservationsViewModel>());

            NavigateSettingsCommand = new RelayCommand(
                () => _navigationService.NavigateTo<SettingsViewModel>());
        }

        private void NavigationStore_PropertyChanged(
            object? sender,
            PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(NavigationStore.CurrentViewModel))
            {
                OnPropertyChanged(nameof(CurrentViewModel));
            }
        }
    }
}
