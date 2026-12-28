using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using WpfNavigation.Stores;
using WpfNavigation.Services;
using WpfNavigation.ViewModels;

namespace WpfNavigation
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            NavigationStore navigationStore = new NavigationStore();

            navigationStore.CurrentViewModel = new HomeViewModel();
            Services.NavigationService navigationService =
                new Services.NavigationService(navigationStore);

            MainViewModel mainViewModel = new MainViewModel(navigationStore, navigationService);

            DataContext = mainViewModel;
        }
    }
}