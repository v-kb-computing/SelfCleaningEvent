using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Utilities
{
    /// <summary>
    /// Implements <see cref="INotifyPropertyChanged"/>
    /// </summary>
    public class NotifyPropetyChanged : INotifyPropertyChanged
    {
        /// <summary>
        /// Occures to indicate that a property of this instance has changed.
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>
        /// If the specified <paramref name="field"/> differes from passed <paramref name="value"/>, 
        /// sets the <paramref name="field"/> with the name="value"/> and raises <see cref="PropertyChanged"/> with <paramref name="propertyName"/>.
        /// </summary>
        /// <typeparam name="T">THe field type</typeparam>
        /// <param name="field">The field-behind to be set</param>
        /// <param name="value">The new value</param>
        /// <param name="propertyName">The propery name.</param>
        public void SetProperty<T>(ref T field, T value, [CallerMemberName] string propertyName = "")
        {
            if(!EqualityComparer<T>.Default.Equals(field, value))
            {
                field = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            }
        }
    }
}
