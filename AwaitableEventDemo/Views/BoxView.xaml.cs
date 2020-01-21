using AwaitableEventDemo.ViewModels;
using System;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;

namespace AwaitableEventDemo.Views
{
    /// <summary>
    /// Interaction logic for BoxView.xaml
    /// </summary>
    public partial class BoxView : UserControl
    {
        #region Devegates
        public delegate void PrimeDelegate();
        #endregion

        #region Fields & Constants
        private readonly DispatcherTimer timer;
        #endregion

        #region Constructor
        public BoxView()
        {
            InitializeComponent();
            this.timer = new DispatcherTimer() { Interval = TimeSpan.FromSeconds(0.1) };
            this.timer.Tick += (s, e) => this.TimerTick();

            this.DataContextChanged += (sender, arg) =>
            {
                this.DataContext.StartResponse += (s, e) => Dispatcher.BeginInvoke(new PrimeDelegate(() => this.timer.Start()));
                this.DataContext.EndResponse   += (s, e) => Dispatcher.BeginInvoke(new PrimeDelegate(() => this.timer.Stop()));
                switch (DataContext)
                {
                    case BoxViewModelSync _: BackgroundEllipse.Stroke = Brushes.DarkOrchid; break;
                    default:                 BackgroundEllipse.Stroke = Brushes.OrangeRed; break;
                }
            };
        }
        #endregion

        #region Properties

        public new BoxViewModelBase DataContext
        {
            get => (BoxViewModelBase)base.DataContext;
            set => base.DataContext = value;
        }
        #endregion

        #region Methods
        private void TimerTick()
        {
            DataContext.ResponsePropgress++;
        }
        #endregion
    }
}
