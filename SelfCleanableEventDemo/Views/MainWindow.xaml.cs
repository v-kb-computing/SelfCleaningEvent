using SelfCleanableEventDemo.ViewModels;
using System.Windows;
using System.Windows.Input;
using Utilities;

namespace SelfCleanableEventDemo.Views
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            this.CloseCommand = new Command(_ => this.Close());
            this.DataContextChanged += (sender, arg) =>
            {
                this.DataContext.CallEnded += (s, e) =>
                {
                    var reportWindow = new ReportWindow() { Owner = this, WindowStartupLocation = WindowStartupLocation.CenterOwner };
                    reportWindow.DataContext = DataContext;
                    reportWindow.ShowDialog();
                };
            };
            InitializeComponent();
        }


        #region Commands
        public ICommand CloseCommand { get; }
        #endregion
        
        #region Properties
        public new MainViewModel DataContext
        {
            get => (MainViewModel)base.DataContext;
            set => base.DataContext = value;
        }
        #endregion
    }
}
