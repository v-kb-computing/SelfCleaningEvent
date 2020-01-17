using System;
using System.Linq;
using System.Text;

namespace Utilities
{
    /// <summary>
    /// A self-cleanable collection.
    /// On adding elements to this collection, their reference-counters are not increased,
    /// so if an added element isn't referenced elsewhere in the application domain, 
    /// it will be automatically removed from the collection after gabarge collecting. 
    /// </summary>
    /// <typeparam name="T">The type of thsaved elements</typeparam>
    public class SelfCleanableCollection<T> : SelfCleanableCollection<T, WeakReference> where T : class
    {
        #region Constructor
        /// <summary>
        /// Initialises an instance of <see cref="SelfCleanableCollection{T}"/>
        /// </summary>
        public SelfCleanableCollection() : base(el => (T)el.Target, el => new WeakReference(el), (s, w) => s == w.Target)
        {}
        #endregion

    }
}
