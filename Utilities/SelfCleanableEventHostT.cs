using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;

namespace Utilities
{
    internal class StrongSubscriber
    {
        public StrongSubscriber(object @ref, MethodInfo methodInfo)
        {
            this.Reference = @ref;
            this.Method = methodInfo;
        }
        public object Reference { get; }
        public MethodInfo Method { get; }
    }
    internal class WeakSubscriber
    {
        public WeakSubscriber(object @ref, MethodInfo methodInfo)
        {
            this.Reference = new WeakReference(@ref);
            this.Method = methodInfo;
        }
        public WeakReference Reference { get; }
        public MethodInfo Method { get; }
    }
    /// <summary>
    /// An event-host with a self-cleanable event.
    /// Subscribing to <see cref="Event"/> doesn't increment the subscriber's reference counter
    /// and thus doesn't prevent the garbage collector from removing the subscriber from memory.
    /// This class is thread-safe.
    /// </summary>
    /// <remarks>
    /// This is made for preventing memory leaks in the cases where the event host has
    /// a longer life span than its subscribers.
    /// CAUTION! Don't use immediate anonymous functions as event handlers with this event host. 
    /// This leads to unpredictable behaviour, since the (generated) captured context object of the immediate anonymous method isn't referenced 
    /// and can in some circumstances be gabarge-collected before the event rises.  
    /// </remarks>
    public class SelfCleanableEventHost<TEventArgs>
    {
        #region Fields & constants
        private readonly SelfCleanableCollection<StrongSubscriber, WeakSubscriber> subscribers;

        private readonly List<object> staticSubscribers = new List<object>();
        private readonly object syncObject = new object();
        #endregion

        #region Constructor
        public SelfCleanableEventHost()
        {
            this.subscribers = new SelfCleanableCollection<StrongSubscriber, WeakSubscriber>(w => ToStrong(w),
                                                                                             s => ToWeak(s),
                                                                                             (s, w) =>
                                                                                                 s.Reference == w.Reference.Target &&
                                                                                                 s.Method == w.Method);
        }
        #endregion

        #region Events
        /// <summary>
        /// Occurs when <see cref="Raise(object, TEventArgs)"/> or <see cref="Raise(TEventArgs)"/> or
        /// <see cref="RaiseAsync(object, TEventArgs)"/> or <see cref="RaiseAsync(TEventArgs)"/>.
        /// Subscribing to this event doesn't increment the subscriber's reference counter.
        /// This event's invocation list is shared with that of <see cref="Event"/>.
        /// </summary>
        public event Func<object, TEventArgs, Task> EventAsync
        {
            add
            {
                AddInvocations(value.GetInvocationList());
            }
            remove
            {
                RemoveInvocations(value.GetInvocationList());
            }
        }

        /// <summary>
        /// Occurs when <see cref="Raise(object, TEventArgs)"/> or <see cref="Raise(TEventArgs)"/> or
        /// <see cref="RaiseAsync(object, TEventArgs)"/> or <see cref="RaiseAsync(TEventArgs)"/>.
        /// Subscribing to this event doesn't increment the subscriber's reference counter.
        /// This event's invocation list is shared with that of <see cref="EventAsync"/>. 
        /// </summary>
        public event EventHandler<TEventArgs> Event
        {
            add
            {
                AddInvocations(value.GetInvocationList());
            }
            remove
            {
                RemoveInvocations(value.GetInvocationList());
            }
        }
        #endregion

        #region Methods
        private void AddInvocations(Delegate[] invocations)
        {
            lock (this.syncObject)
            {
                foreach (var del in invocations.Where(el => el != null))
                {
                    var target = del.Target;
                    if (target != null)
                    {
                        subscribers.Add((new StrongSubscriber(target, del.GetMethodInfo())));
                    }
                    else
                    {
                        var obj = new object();
                        this.staticSubscribers.Add(obj);
                        this.subscribers.Add((new StrongSubscriber(obj, del.GetMethodInfo())));
                    }
                }
            }
        }

        private void RemoveInvocations(Delegate[] invocations)
        {
            lock (this.syncObject)
            {
                foreach (var del in invocations.Where(el => el != null))
                {
                    var target = del.Target;
                    if (target != null)//is non-static
                    {
                        var toRemove = this.subscribers
                            .LastOrDefault(x =>
                                object.ReferenceEquals(x.Reference, del.Target) &&
                                x.Method == del.GetMethodInfo());
                        if (toRemove != null)
                            this.subscribers.RemoveLast(toRemove);
                    }
                    else//is static
                    {
                        var toRemove = this.subscribers.LastOrDefault(el => el.Method == del.GetMethodInfo());
                        if (toRemove != null)
                        {
                            this.subscribers.RemoveLast(toRemove);
                            this.staticSubscribers.Remove(toRemove.Reference);
                        }
                    }
                }
            }
        }

        private static StrongSubscriber ToStrong(WeakSubscriber wr)
        {
            var context = wr.Reference.Target;
            if (context != null)
            {
                return new StrongSubscriber(context, wr.Method);
            }
            else
            {
                return null;
            }
        }
        private static WeakSubscriber ToWeak(StrongSubscriber sr)
        {
            return new WeakSubscriber(sr.Reference, sr.Method);
        }

        /// <summary>
        /// Raises <see cref="Event"/> and then <see cref="EventAsync"/> with the specified event data <paramref name="args"/>, using this instance as the sender.
        /// If there are any async event handlers, subscribed through <see cref="EventAsync"/>, they are awaited befor return.
        /// </summary>
        /// <param name="args">The <see cref="TEventArgs"/> instance containing the event data.</param>
        public void Raise(TEventArgs args)
        {
            Raise(this, args);
        }
        /// <summary>
        /// Raises <see cref="Event"/> and then <see cref="EventAsync"/> with the specified sender <paramref name="sender"/> and the specified event data <paramref name="args"/>.
        /// If there are any async event handlers, subscribed through <see cref="EventAsync"/>, they are awaited befor return.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="args">The <see cref="TEventArgs"/> instance containing the event data.</param>
        public void Raise(object sender, TEventArgs args)
        {
            RaiseAsync(sender, args).Wait();
        }
        /// <summary>
        /// Raises <see cref="Event"/> with the specified event data <paramref name="args"/>, using this instance as the sender
        /// and returns the when-all task of all individual async event handlers, if any.
        /// The syncronous event handlers are called in a usual way.
        /// </summary> 
        /// <param name="args">The <see cref="TEventArgs"/> instance containing the event data.</param>
        /// <returns>The task that gathers all individual async event handlers, if any, in <see cref="Task.WhenAll(Task[])"/></returns>
        public async Task RaiseAsync(TEventArgs args)
        {
            await RaiseAsync(this, args);
        }
        /// <summary>
        /// Raises <see cref="Event"/> with the specified sender <paramref name="sender"/> and the specified event data <paramref name="args"/>
        /// and returns the when-all task of all individual async event handlers.
        /// The syncronous event handlers are called in a usual way.     
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="args">The <see cref="TEventArgs"/> instance containing the event data.</param>
        /// <returns>The task that gathers all individual async event handlers, if any, in <see cref="Task.WhenAll(Task[])"/></returns>
        public async Task RaiseAsync(object sender, TEventArgs args)
        {
            StrongSubscriber[] snapshotSubscribers = null;
            object[] snapshotStaticSubscribers = null;

            lock (this.syncObject)
            {
                snapshotSubscribers = this.subscribers.ToArray();
                snapshotStaticSubscribers = this.staticSubscribers.ToArray();
            }
            var tasks = new List<Task>();
            foreach (var subscriber in snapshotSubscribers.Where(el => el != null))
            {
                var context = subscriber.Reference;
                if (context != null)
                {
                    Task ret = default;
                    if (!this.staticSubscribers.Contains(context))
                    {
                        ret = subscriber.Method.Invoke(context, new[] { sender, args }) as Task;
                    }
                    else
                    {
                        ret = subscriber.Method.Invoke(null, new[] { sender, args }) as Task;
                    }
                    if (ret != null)
                    {
                        tasks.Add(ret);
                    }
                }
            }
            await Task.WhenAll(tasks);
        }
        #endregion
    }
}

