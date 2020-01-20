using System.Windows;
using System.Windows.Input;
using AwaitableEventDemo.ViewModels;
using Utilities;

namespace AwaitableEventDemo.Views
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        #region Devegates
        public delegate void PrimeDelegate();
        #endregion

        #region Fields & Constants
        private Window progressIndicator;
        #endregion

        #region Constructor
        public MainWindow()
        {
            this.CloseCommand = new Command(_ => this.Close());
            DataContext = new MainViewModel();
            InitializeComponent();
        }
        #endregion

        #region Commands
        public ICommand CloseCommand { get; }
        #endregion

        #region Properties
        public new MainViewModel DataContext
        {
            get => (MainViewModel)base.DataContext;
            set
            {
                base.DataContext = value;

                DataContext.StartCall += (s, e) => Dispatcher.BeginInvoke(new PrimeDelegate(() =>
                {
                    this.progressIndicator = new BusyWindow() { Owner = this, WindowStartupLocation = WindowStartupLocation.CenterOwner };
                    this.progressIndicator.ShowDialog();
                }));

                DataContext.EndCall += (s, e) => Dispatcher.BeginInvoke(new PrimeDelegate(() =>
                {
                    this.progressIndicator.Close();
                }));
            }
        }
        #endregion
    }
}
