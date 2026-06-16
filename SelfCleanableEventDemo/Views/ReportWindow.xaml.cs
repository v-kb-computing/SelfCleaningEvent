using System.Windows;
using System.Windows.Input;

using Utilities;

namespace SelfCleanableEventDemo.Views
{
    /// <summary>
    /// Interaction logic for ReportWindow.xaml
    /// </summary>
    public partial class ReportWindow : Window
    {
        public ReportWindow()
        {

            this.CloseCommand = new Command(_ => this.Close());
            InitializeComponent();
        }
        #region Commands
        public ICommand CloseCommand { get; }
        #endregion


    }
}
