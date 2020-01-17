using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SelfCleanableEventDemo
{
    /// <summary>
    /// Native event host class for comparing its behaviour with <see cref="SelfCleanableEventHost{TEventArgs}"/> 
    /// </summary>
    /// <typeparam name="TEventArgs">The type of the event argument.</typeparam>
    class NativeEventHost<TEventArgs>
    {
        public event EventHandler<TEventArgs> Event;

        /// <summary>
        /// Raises <see cref="Event"/> with the specified <paramref name="argument"/>.
        /// </summary>
        /// <param name="argument">THe event argument</param>
        public void Raise(TEventArgs argument) => Event?.Invoke(this, argument);
    }
}
