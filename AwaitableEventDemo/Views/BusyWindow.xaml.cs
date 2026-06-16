using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace AwaitableEventDemo.Views
{
    /// <summary>
    /// Interaction logic for BusyWindow.xaml
    /// </summary>
    public partial class BusyWindow : Window
    {
        public BusyWindow()
        {
            InitializeComponent();
            this.Grid.Loaded += this.ControlLoaded;
        }

        private void ControlLoaded(object sender, RoutedEventArgs e)
        {
            var senderGrid = sender as Grid;
            var doubleAnimation = new DoubleAnimation(360, 0, new Duration(TimeSpan.FromSeconds(5)));
            var rotateTransform = new RotateTransform() { CenterX = senderGrid.Width / 2, CenterY = senderGrid.Height / 2 };
            this.Grid.LayoutTransform = rotateTransform;
            doubleAnimation.RepeatBehavior = RepeatBehavior.Forever;
            rotateTransform.BeginAnimation(RotateTransform.AngleProperty, doubleAnimation);
        }
    }
}
