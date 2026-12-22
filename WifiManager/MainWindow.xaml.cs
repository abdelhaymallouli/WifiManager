using WifiManager.Services;
using WifiManager.ViewModels;
using System.Windows;

namespace WifiManager
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow() : this(new WindowsWifiScanner())
        {
        }

        public MainWindow(IWifiScanner wifiScanner)
        {
            InitializeComponent();
            DataContext = new MainWindowViewModel(wifiScanner);

            Loaded += OnWindowLoaded;
        }

        public async void OnWindowLoaded(object sender, RoutedEventArgs e)
        {
            if (DataContext is MainWindowViewModel viewModel)
            {
                await viewModel.InitializeAsync();
            }
        }
    }
}