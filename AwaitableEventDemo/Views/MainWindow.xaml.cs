using System;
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

            this.HelpClasscSubscriberCommand    = new Command(_ => this.ShowHelpClasscSubscriber());
            this.HelpAwaitableSubscriberCommand = new Command(_ => this.ShowHelpAwaitableSubscriber());
            this.HelpRaiseSyncCommand           = new Command(_ => this.ShowHelpRaiseSync());
            this.HelpRaiseAsyncCommand          = new Command(_ => this.ShowHelpRaiseAsync());

            DataContext = new MainViewModel();
            InitializeComponent();
        }
        #endregion

        #region Commands
        public ICommand CloseCommand { get; }
        public ICommand HelpClasscSubscriberCommand { get; }
        public ICommand HelpAwaitableSubscriberCommand { get; }
        public ICommand HelpRaiseSyncCommand { get; }
        public ICommand HelpRaiseAsyncCommand { get; }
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

        #region Methods
        private void ShowHelpRaiseAsync()
        {
            var help = new RaiseAsyncHelpWindow { Owner = this, WindowStartupLocation = WindowStartupLocation.CenterOwner };
            help.ShowDialog();
        }

        private void ShowHelpRaiseSync()
        {
            var help = new RaiseSyncHelpWindow { Owner = this, WindowStartupLocation = WindowStartupLocation.CenterOwner };
            help.ShowDialog();
        }

        private void ShowHelpAwaitableSubscriber()
        {
            var help = new AwaitableEventHelpWindow { Owner = this, WindowStartupLocation = WindowStartupLocation.CenterOwner }; ;
            help.ShowDialog();
        }

        private void ShowHelpClasscSubscriber()
        {
            var help = new ClassicEventHelpWindow { Owner = this, WindowStartupLocation = WindowStartupLocation.CenterOwner }; ;
            help.ShowDialog();
        }
        #endregion
    }
}
