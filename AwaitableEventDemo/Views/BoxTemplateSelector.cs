using AwaitableEventDemo.ViewModels;

using System.Windows;
using System.Windows.Controls;

namespace AwaitableEventDemo.Views
{
    /// <summary>
    /// Selects data templates dependently upon the view model type:
    /// <see cref="BoxViewModelSync"/> or
    /// <see cref="BoxViewModelAsync"/> or
    /// </summary>
    public class BoxTemplateSelector : DataTemplateSelector
    {
        /// <inheritdoc/>
        public override DataTemplate SelectTemplate(object item, DependencyObject container)
        {
            var elemnt = container as FrameworkElement;
            switch (item)
            {
                case BoxViewModelSync _: return elemnt.FindResource("NormaBoxTemplate") as DataTemplate;
                case BoxViewModelAsync _: return elemnt.FindResource("AsyncBoxTemplate") as DataTemplate;
                default: return base.SelectTemplate(item, container);
            }
        }
    }
}
