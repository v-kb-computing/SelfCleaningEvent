using System;
using System.Collections.Generic;
using System.Linq;

namespace Utilities
{
    /// <summary>
    /// Self-cleanable enumerator.
    /// </summary>
    /// <typeparam name="T">The "strong" reference type of the enumerator's items, that is what is intended to be stored.</typeparam>
    /// <typeparam name="W">The counterpart "weak" reference type of the enumerator's items, that is what is stored in the reality.
    /// Can either be <see cref="WeakReference"/> or have some properties of type <see cref="WeakReference"/>.
    /// </typeparam>
    internal class SelfCleanableCollectionEnumerator<T, W> : IEnumerator<T> where T : class
    {
        #region Fields & constants
        private readonly List<W> list;
        private readonly Func<W, T> strongReferenceFunc;
        private readonly Func<T, W> weakReferenceFunc;
        private readonly Func<T, W, bool> match;
        int counter = 0;
        #endregion

        #region Construcor
        /// <summary>
        /// Initializes an instance of <see cref="SelfCleanableCollectionEnumerator{T, W}"/>
        /// </summary>
        /// <param name="strongReferenceFunc">Converts the stored ("week") type to the consumer's "strong" type. 
        /// If the content (<typeparamref name="T"/>-type) of a stored "weak-reference" instance has already been gabarge-collected,
        /// <paramref name="strongReferenceFunc"/> should return <c>null.</c>.
        /// </param>
        /// <param name="weakReferenceFunc">The inversion of <paramref name="strongReferenceFunc"/>, 
        /// i.e. convertions of the the consumer's "strong" type to the stored "weak" reference type.</param>
        /// <param name="match">Is-equal predicate, that mathches the <typeparamref name="T"/>instances with the <typeparamref name="W"/>.
        /// Note that <paramref name="weakReferenceFunc"/> in the rule always returns a new "weak reference" instance.</param>
        internal SelfCleanableCollectionEnumerator(Func<W, T> strongReferenceFunc, Func<T, W> weakReferenceFunc, Func<T, W, bool> match)
        {
            this.list = new List<W>();
            this.strongReferenceFunc = strongReferenceFunc;
            this.weakReferenceFunc = weakReferenceFunc;
            this.match = match;
        }
        #endregion

        #region Methods
        /// <summary>
        /// Appends a single <paramref name="element"/> to the collection.
        /// The element remains in the collection as long as it is referenced elsewhere in the application domain.
        /// </summary>
        /// <param name="element">The element to append.</param>
        public void Add(T element)
        {
            this.list.Add(this.weakReferenceFunc(element));
        }
        /// <summary>
        /// Appends the element of the <paramref name="source"/> to the collection 
        /// in the same order as their are enumerated in the <paramref name="source"/>.
        /// The elements remains in the collection as long as 
        /// they are referenced elsewhere in the application domain.
        /// </summary>
        /// <param name="source">The source collection</param>
        public void Add(IEnumerable<T> source)
        {
            foreach (T element in source)
            {
                this.list.Add(this.weakReferenceFunc(element));
            }
        }

        /// <summary>
        /// Removes the first occurance of specified <paramref name="element"/> from the collection in the meaning of <see cref="match"/>.
        /// If the specified <paramref name="element"/> doesn't exist in the collection, 
        /// the behaviour is as in <see cref="List{T}.Remove(T)"/>.
        /// </summary>
        /// <param name="element">The element to be removed.</param>
        public void RemoveFirst(T element)
        {
            var elementToRemove = this.list.FirstOrDefault(weak =>this.match(element, weak));
            this.list.Remove(elementToRemove);
        }
        /// <summary>
        /// Removes the last occurance of specified <paramref name="element"/> from the collection in the meaning of <see cref="match"/>.
        /// If the specified <paramref name="element"/> doesn't exist in the collection, 
        /// the behaviour is as in <see cref="List{T}.Remove(T)"/>.
        /// </summary>
        /// <param name="element">The element to be removed.</param>
        public void RemoveLast(T element)
        {
            var elementToRemove = this.list.LastOrDefault(weak => this.match(element, weak));
            this.list.Remove(elementToRemove);
        }
        /// <summary>
        /// Removes all occurance of specified <paramref name="element"/> from the collection, if any.
        /// If the specified <paramref name="element"/> doesn't exist in the collection, 
        /// the behaviour is as in <see cref="List{T}.RemoveAll(Predicate{T})"/>, where the predicate is <see cref="match"/>.
        /// </summary>
        /// <param name="element">The element to be removed.</param>
        internal void RemoveAll(T element) 
        {
            this.list.RemoveAll(weak => this.match(element, weak));
        }

        /// <summary>
        /// Empties the collection.
        /// </summary>
        public void Clear()
        {
            this.list.Clear();
        }
        #endregion

        #region IEnumerator<T> Members
        /// <inheritdoc/>
        public T Current
        {
            get; private set;
        }

        #endregion

        #region IDisposable Members

        /// <inheritdoc/>
        public void Dispose()
        {
            //nothing. This isn't a public class.
        }

        #endregion

        #region IEnumerator Members

        /// <inheritdoc/>
        object System.Collections.IEnumerator.Current
        {
            get
            {
                return this.Current;
            }
        }

        /// <summary>
        /// Advances the enumerator to the next element (<typeparamref name="W"/>-type) which can be converted to a not-null <typeparamref name="T"/>-type. 
        /// if one or more null-resulting (in the meaning of a<see cref="strongReferenceFunc"/>) <typeparamref name="W"/>-type elements are ancountered on the way to thex valid element, they are removed.
        /// </summary>
        /// <returns><c>true</c> if <see cref="Current"/> contains next not-null <typeparamref name="T"/>-typed element of the collection,
        /// otherwise <c>false</c>.</returns>
        public bool MoveNext()
        {
            while (this.counter < this.list.Count)
            {
                T currentStrong =  this.strongReferenceFunc(this.list[this.counter]);
                if (currentStrong != null)
                {
                    this.Current = currentStrong;
                    this.counter++;
                    return true;
                }
                else
                {
                    this.list.RemoveAt(this.counter);
                }
            }
            this.Current = default;
            return false;
        }

        /// <inheritdoc/>
        public void Reset()
        {
            this.counter = 0;
            this.Current = default;
        }

        #endregion
    }

}
