using System;
using System.Collections.Generic;

namespace Utilities
{
    /// <summary>
    /// A self-cleanable collection.
    /// On adding elements to this collection, their reference-counters are not increased,
    /// so if an added element isn't referenced elsewhere in the application domain, 
    /// it will be automatically removed from the collection after gabarge collecting. 
    /// </summary>
    /// <typeparam name="S">The type of the elements that are intended to be saved in the collection, the consumer's type.</typeparam>
    /// <typeparam name="W">The no-reference-counter counterpart of <typeparamref name="S"/>, that either is <see cref="WeakReference"/>/<see cref="WeakReference{T}"/>
    /// or saves some properties of <typeparamref name="S"/> as <see cref="WeakReference"/>. This is the type of the saved elements in the realty.</typeparam>
    public class SelfCleanableCollection<S,W> : IEnumerable<S> where S : class
    {
        #region Fields & Constants
        private readonly SelfCleanableCollectionEnumerator<S, W> enumerator;
        #endregion

        #region Constructor
        /// <summary>
        /// Initialises an instance of <see cref="SelfCleanableCollection{T,W}"/>
        /// </summary>
        /// <param name="toStrong">Transforms the dtored instance of type <typeparamref name="W"/> 
        /// to an instance that consumer thought they have stored. If this funciton returns <c>null, 
        /// the related stored instance is skept when enumerating and removed from the collection</param>
        /// <param name="toWeak">Transforms the consumer-provided instance of type <typeparamref name="S"/> 
        /// to an instance that is stored in the collection.</param>
        /// <param name="match">Finds the match between consumer-provied instances of type <typeparamref name="S"/>
        /// and stored instances ow type <typeparamref name="W"/>. Has effect only for 
        /// <see cref="SelfCleanableCollection{S, W}.RemoveFirst(S)"/>, 
        /// <see cref="SelfCleanableCollection{S, W}.RemoveLast(S)"/>, and 
        /// <see cref="SelfCleanableCollection{S, W}.RemoveAll(S)"/>. </param>
        public SelfCleanableCollection(Func<W, S> toStrong, Func<S, W> toWeak, Func<S, W, bool> match)
        {
            this.enumerator = new SelfCleanableCollectionEnumerator<S, W>(toStrong, toWeak, match);
        }
        #endregion

        #region Methods
        /// <summary>
        /// Appends a single <paramref name="element"/> to the collection.
        /// The element remains in the collection as long as it is referenced elsewhere in the application domain.
        /// </summary>
        /// <param name="element">The element to append.</param>
        public void Add(S element)
        {
            this.enumerator.Add(element);
        }

        /// <summary>
        /// Appends the element of the <paramref name="source"/> to the collection 
        /// in the same order as their are enumerated in the <paramref name="source"/>.
        /// The elements remains in the collection as long as 
        /// they are referenced elsewhere in the application domain.
        /// </summary>
        /// <param name="source">The source collection</param>
        public void Add(IEnumerable<S> source)
        {
            this.enumerator.Add(source);
        }

        /// <summary>
        /// Empties the collection.
        /// </summary>
        public void Clear()
        {
            this.enumerator.Clear();
        }

        /// <summary>
        /// Removes the first occurance of specified <paramref name="element"/> from the collection, if it exists.
        /// If the specified <paramref name="element"/> doesn't exist in the collection, 
        /// the behaviour is as in <see cref="List{T}.Remove(T)"/>.
        /// </summary>
        /// <param name="element">The element to be removed.</param>
        public void RemoveFirst(S element)
        {
            this.enumerator.RemoveFirst(element);
        }
        /// <summary>
        /// Removes the last occurance of specified <paramref name="element"/> from the collection, if it exists.
        /// If the specified <paramref name="element"/> doesn't exist in the collection, 
        /// the behaviour is as in <see cref="List{T}.Remove(T)"/>.
        /// </summary>
        /// <param name="element">The element to be removed.</param>
        public void RemoveLast(S element)
        {
            this.enumerator.RemoveLast(element);
        }
        /// <summary>
        /// Removes all occurance of specified <paramref name="element"/> from the collection, if any.
        /// </summary>
        /// <param name="element">The element to be removed.</param>
        public void RemoveAll(S element)
        {
            this.enumerator.RemoveAll(element);
        }

        #region IEnumerable<T> Members

        public IEnumerator<S> GetEnumerator()
        {
            this.enumerator.Reset();
            return this.enumerator;
        }

        #endregion

        #region IEnumerable Members

        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return this.GetEnumerator();
        }

        #endregion
        #endregion
    }    
}
