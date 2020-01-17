using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nito.AsyncEx;
using Utilities;

namespace Utilities.Test
{
    [TestClass]
    public class SelfCleanableEventHostTests
    {
        List<int> _argumentRecorder;
        CallBackRecorder _subscriber1;
        CallBackRecorder _subscriber2;
        private static List<int> _sequenceRecorder = new List<int>();

        [TestInitialize]
        public void TestInit()
        {
            _argumentRecorder = new List<int>();
            _subscriber1 = new CallBackRecorder(null, _argumentRecorder);
            _subscriber2 = new CallBackRecorder(null, _argumentRecorder);
            _staticCouter = 0;
            _sequenceRecorder.Clear();
        }
        /// <summary>
        /// Native event host class for comparing its behaviour with <see cref="SelfCleanableEventHost{TEventArgs}"/> 
        /// </summary>
        /// <typeparam name="TEventArgs">The type of the event arguments.</typeparam>
        class EventHost<TEventArgs>
        {
            public event EventHandler<TEventArgs> Event;

            public void Raise(TEventArgs args)
            {
                if (Event != null)
                    Event.Invoke(this, args);
            }
        }
        class CallBackRecorder
        {
            private readonly List<CallBackRecorder> _recorderCallback;
            private readonly List<int> _recorderArgument;
            private readonly List<object> _recorderSender;

            public CallBackRecorder(List<CallBackRecorder> recorderCallback, List<int> recorderArgument = null, List<object> recorderSender = null)
            {
                this._recorderCallback = recorderCallback;
                this._recorderArgument = recorderArgument;
                this._recorderSender = recorderSender;
            }

            public void Handler(object sender, int args)
            {
                this.HandlerAsync(sender, args);
            }
            public Task HandlerAsync(object sender, int args)
            {
                lock (this)
                {
                    if (_recorderCallback != null)
                        this._recorderCallback.Add(this);

                    if (_recorderArgument != null)
                        _recorderArgument.Add(args);

                    if (_recorderSender != null)
                        _recorderSender.Add(sender);

                    return Task.CompletedTask;
                }
            }
            private void PrivateHandler(object sender, int args)
            {
                PrivateHandlerAsync(sender, args).Wait();
            }

            private Task PrivateHandlerAsync(object sender, int args)
            {
                if (_recorderCallback != null)
                    this._recorderCallback.Add(this);

                if (_recorderArgument != null)
                    _recorderArgument.Add(args);

                if (_recorderSender != null)
                    _recorderSender.Add(sender);

                return Task.CompletedTask;
            }

            public void SubscribePrivate(SelfCleanableEventHost<int> eventHost)
            {
                eventHost.Event += PrivateHandler;
            }
            public void SubscribePrivateAsync(SelfCleanableEventHost<int> eventHost)
            {
                eventHost.EventAsync += PrivateHandlerAsync;
            }
        }
        [TestMethod]
        public void CallsBack_AllFuncAndHandlerSubscribers_InTheOrderOfSubscription()
        {
            //arrange
            var callBackRecorder = new List<CallBackRecorder>();
            var target = new SelfCleanableEventHost<int>();
            var subscriber1 = new CallBackRecorder(callBackRecorder);
            var subscriber2 = new CallBackRecorder(callBackRecorder);
            var subscriber3 = new CallBackRecorder(callBackRecorder);

            target.Event        += subscriber1.Handler;
            target.EventAsync   += subscriber2.HandlerAsync;
            target.Event        += subscriber3.Handler;

            //act
            target.Raise(0);

            //assert
            Assert.AreEqual(3, callBackRecorder.Count);
            Assert.AreSame(subscriber1, callBackRecorder[0]);
            Assert.AreSame(subscriber2, callBackRecorder[1]);
            Assert.AreSame(subscriber3, callBackRecorder[2]);
        }

        [TestMethod]
        public void OnRaise_WaitsFor_AllAsyncSubscribers()
        {
            // arrange
            var target = new SelfCleanableEventHost<int>();
            var called1 = 0;
            var called2 = 0;
            var called3 = 0;
            var called4 = 0;
            Func<object, int, Task> eventHandler1 = async (s, e) => await Task.Delay(100).ContinueWith(_ => called1++);
            Func<object, int, Task> eventHandler2 = async (s, e) => await Task.Delay(100).ContinueWith(_ => called2++);
            Func<object, int, Task> eventHandler3 = async (s, e) => await Task.Delay(100).ContinueWith(_ => called3++);
            EventHandler<int> eventHandler4 = (s, e) => { called4++; };

            target.EventAsync += eventHandler1;
            target.EventAsync += eventHandler2;
            target.EventAsync += eventHandler3;
            target.Event += eventHandler4;
            var expected = 4;

            // act
            target.Raise(default);

            // assert
            var actual = called1 + called2 + called3 + called4;
            Assert.AreEqual(expected, actual);
        }
        [TestMethod]
        public void OnRaise_WithSender_WaitsFor_AllAsyncSubscribers()
        {
            // arrange
            var target = new SelfCleanableEventHost<int>();
            var called1 = 0;
            var called2 = 0;
            var called3 = 0;
            var called4 = 0;
            Func<object, int, Task> eventHandler1 = async (s, e) => await Task.Delay(100).ContinueWith(_ => called1++);
            Func<object, int, Task> eventHandler2 = async (s, e) => await Task.Delay(100).ContinueWith(_ => called2++);
            Func<object, int, Task> eventHandler3 = async (s, e) => await Task.Delay(100).ContinueWith(_ => called3++);
            EventHandler<int> eventHandler4 = (s, e) => { called4++; };

            target.EventAsync += eventHandler1;
            target.EventAsync += eventHandler2;
            target.EventAsync += eventHandler3;
            target.Event += eventHandler4;
            var expected = 4;

            // act
            target.Raise( new object(), default);

            // assert
            var actual = called1 + called2 + called3 + called4;
            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        [Timeout(1000)]
        public void OnRaiseAsync_NotAwaited_ReturnsInstantly_IfThereAre_AsyncLongLastingSubscribers()
        {
            // arrange
            var target = new SelfCleanableEventHost<int>();
            var evnt = new AutoResetEvent(false);

            Func<object, int, Task> eventHandler1 = async (s, e) => await Task.Run(() => evnt.WaitOne());
            Func<object, int, Task> eventHandler2 = async (s, e) => await Task.Run(() => evnt.WaitOne());
            Func<object, int, Task> eventHandler3 = async (s, e) => await Task.Run(() => evnt.WaitOne());
            target.EventAsync += eventHandler1;
            target.EventAsync += eventHandler2;
            target.EventAsync += eventHandler3;

            // act
            var taskWhenAll = target.RaiseAsync(default);

            // assert
            Assert.AreNotEqual(TaskStatus.RanToCompletion,  taskWhenAll.Status);
            Assert.AreNotEqual(TaskStatus.Canceled,         taskWhenAll.Status);
            Assert.AreNotEqual(TaskStatus.Faulted,          taskWhenAll.Status);

            // cleanup
            evnt.Set();
        }
        [TestMethod]
        [Timeout(10000)]
        public void OnRaiseAsync_Returns_WhenAllTask_OfIndividualSubscribers_ReturnedTasks()
        {
            // arrange
            var target = new SelfCleanableEventHost<int>();

            var evnt1 = new AutoResetEvent(false);
            var evnt2 = new AutoResetEvent(false);
            var evnt3 = new AutoResetEvent(false);

            Func<object, int, Task> eventHandler1 = async (s, e) => await Task.Run(() => evnt1.WaitOne());
            Func<object, int, Task> eventHandler2 = async (s, e) => await Task.Run(() => evnt2.WaitOne());
            Func<object, int, Task> eventHandler3 = async (s, e) => await Task.Run(() => evnt3.WaitOne());

            target.EventAsync += eventHandler1;
            target.EventAsync += eventHandler2;
            target.EventAsync += eventHandler3;

            // act
            var taskWhenAll = target.RaiseAsync(default);

            // assert
            Assert.IsFalse(taskWhenAll.Wait(100));

            evnt1.Set();
            Assert.IsFalse(taskWhenAll.Wait(100));

            evnt2.Set();
            Assert.IsFalse(taskWhenAll.Wait(100));

            evnt3.Set();
            taskWhenAll.Wait();
        }

        [TestMethod]
        [Timeout(10000)]
        public void OnRaiseAsync_WithSender_Returns_WhenAllTask_OfIndividualSubscribers_ReturnedTasks()
        {
            // arrange
            var target = new SelfCleanableEventHost<int>();

            var evnt1 = new AutoResetEvent(false);
            var evnt2 = new AutoResetEvent(false);
            var evnt3 = new AutoResetEvent(false);

            Func<object, int, Task> eventHandler1 = async (s, e) => await Task.Run(() => evnt1.WaitOne());
            Func<object, int, Task> eventHandler2 = async (s, e) => await Task.Run(() => evnt2.WaitOne());
            Func<object, int, Task> eventHandler3 = async (s, e) => await Task.Run(() => evnt3.WaitOne());

            target.EventAsync += eventHandler1;
            target.EventAsync += eventHandler2;
            target.EventAsync += eventHandler3;

            // act
            var taskWhenAll = target.RaiseAsync(new object(), default);

            // assert
            Assert.IsFalse(taskWhenAll.Wait(100));

            evnt1.Set();
            Assert.IsFalse(taskWhenAll.Wait(100));

            evnt2.Set();
            Assert.IsFalse(taskWhenAll.Wait(100));

            evnt3.Set();
            taskWhenAll.Wait();
        }

        [TestMethod]
        public void OnRaiseAsync_WithSender_NotAwaited_ReturnsInstantly_IfThereAre_AsyncLongLastingSubscribers()
        {
            // arrange
            var target = new SelfCleanableEventHost<int>();
            var evnt = new AutoResetEvent(false);

            Func<object, int, Task> eventHandler1 = async (s, e) => await Task.Run(() => evnt.WaitOne());
            Func<object, int, Task> eventHandler2 = async (s, e) => await Task.Run(() => evnt.WaitOne());
            Func<object, int, Task> eventHandler3 = async (s, e) => await Task.Run(() => evnt.WaitOne());

            target.EventAsync += eventHandler1;
            target.EventAsync += eventHandler2;
            target.EventAsync += eventHandler3;

            // act
            var taskWhenAll = target.RaiseAsync(new Object(), default);

            // assert
            Assert.AreNotEqual(TaskStatus.RanToCompletion, taskWhenAll.Status);
            Assert.AreNotEqual(TaskStatus.Canceled, taskWhenAll.Status);
            Assert.AreNotEqual(TaskStatus.Faulted, taskWhenAll.Status);

            // cleanup
            evnt.Set();
        }

        [TestMethod]
        public void OnRaiseAsync_WithSender_PassesSender_ToHandler()
        {
            // arrange
            var target = new SelfCleanableEventHost<int>();
            var evnt = new AutoResetEvent(false);

            var expected = new object();
            Func<object, int, Task> eventHandler1 = async (actual, e) => await Task.Run(() => Assert.AreSame(expected, actual));
            Func<object, int, Task> eventHandler2 = async (actual, e) => await Task.Run(() => Assert.AreSame(expected, actual));
            Func<object, int, Task> eventHandler3 = async (actual, e) => await Task.Run(() => Assert.AreSame(expected, actual));

            target.EventAsync += eventHandler1;
            target.EventAsync += eventHandler2;
            target.EventAsync += eventHandler3;

            // act
            var taskWhenAll = target.RaiseAsync(expected, default);

            // assert
            taskWhenAll.Wait();
            Assert.AreEqual(TaskStatus.RanToCompletion, taskWhenAll.Status);
        }

        [TestMethod]
        public void OnRaiseAsync_CallsBack_SameSubscriber_AsManyTimesAsSubscribed()
        {
            // arrange
            var target = new SelfCleanableEventHost<int>();
            var callBackRecorder = new List<CallBackRecorder>();

            var subscriber = new CallBackRecorder(callBackRecorder);

            target.EventAsync += subscriber.HandlerAsync;
            target.EventAsync += subscriber.HandlerAsync;
            target.EventAsync += subscriber.HandlerAsync;

            // act
            var taskWhenAll = target.RaiseAsync(default);

            // assert
            taskWhenAll.Wait();
            Assert.AreEqual(TaskStatus.RanToCompletion, taskWhenAll.Status);

            Assert.AreEqual(3, callBackRecorder.Count);
            Assert.IsTrue(callBackRecorder.All(el=> el==subscriber));
        }

        [TestMethod]
        public void OnRaiseAsync_WithSender_CallsBack_SameSubscriber_AsManyTimesAsSubscribed()
        {
            // arrange
            var target = new SelfCleanableEventHost<int>();
            var callBackRecorder = new List<CallBackRecorder>();

            var subscriber = new CallBackRecorder(callBackRecorder);

            target.EventAsync += subscriber.HandlerAsync;
            target.EventAsync += subscriber.HandlerAsync;
            target.EventAsync += subscriber.HandlerAsync;

            // act
            var taskWhenAll = target.RaiseAsync(new object(), default);

            // assert
            taskWhenAll.Wait();
            Assert.AreEqual(TaskStatus.RanToCompletion, taskWhenAll.Status);

            Assert.AreEqual(3, callBackRecorder.Count);
            Assert.IsTrue(callBackRecorder.All(el => el == subscriber));
        }

        [TestMethod]
        public void OnRaiseAsync_DoesntCallBack_UnsubscribedInstances()
        {
            //arrange
            var callBackRecorder = new List<CallBackRecorder>();
            var target = new SelfCleanableEventHost<int>();
            var subscriber1 = new CallBackRecorder(callBackRecorder);
            var subscriber2 = new CallBackRecorder(callBackRecorder);

            target.EventAsync += subscriber1.HandlerAsync;
            target.EventAsync += subscriber1.HandlerAsync;

            target.EventAsync += subscriber2.HandlerAsync;
            target.EventAsync += subscriber2.HandlerAsync;
            target.EventAsync += subscriber2.HandlerAsync;

            target.EventAsync -= subscriber1.HandlerAsync;
            target.EventAsync -= subscriber1.HandlerAsync;

            // act
            var taskWhenAll = target.RaiseAsync(default);

            //assert
            taskWhenAll.Wait();
            Assert.AreEqual(TaskStatus.RanToCompletion, taskWhenAll.Status);

            Assert.AreEqual(3, callBackRecorder.Count);
            Assert.AreSame(subscriber2, callBackRecorder[0]);
            Assert.AreSame(subscriber2, callBackRecorder[1]);
            Assert.AreSame(subscriber2, callBackRecorder[2]);
        }

        [TestMethod]
        public void OnRaiseAsync_WithhSender_DoesntCallBack_UnsubscribedInstances()
        {
            //arrange
            var callBackRecorder = new List<CallBackRecorder>();
            var target = new SelfCleanableEventHost<int>();
            var subscriber1 = new CallBackRecorder(callBackRecorder);
            var subscriber2 = new CallBackRecorder(callBackRecorder);

            target.EventAsync += subscriber1.HandlerAsync;
            target.EventAsync += subscriber1.HandlerAsync;

            target.EventAsync += subscriber2.HandlerAsync;
            target.EventAsync += subscriber2.HandlerAsync;
            target.EventAsync += subscriber2.HandlerAsync;

            target.EventAsync -= subscriber1.HandlerAsync;
            target.EventAsync -= subscriber1.HandlerAsync;

            // act
            var taskWhenAll = target.RaiseAsync(new object(), default);

            //assert
            taskWhenAll.Wait();
            Assert.AreEqual(TaskStatus.RanToCompletion, taskWhenAll.Status);

            Assert.AreEqual(3, callBackRecorder.Count);
            Assert.AreSame(subscriber2, callBackRecorder[0]);
            Assert.AreSame(subscriber2, callBackRecorder[1]);
            Assert.AreSame(subscriber2, callBackRecorder[2]);
        }

        [TestMethod]
        public async Task  OnRaiseAsync_CallsBack_SubscribedInstance_WithPrivateAwaitableCallback()
        {
            //arrange
            var callBackRecorder = new List<CallBackRecorder>();
            var target = new SelfCleanableEventHost<int>();
            var subscriber1 = new CallBackRecorder(callBackRecorder);
            subscriber1.SubscribePrivateAsync(target);

            //act
            await target.RaiseAsync(0);

            //assert
            Assert.AreEqual(1, callBackRecorder.Count);
            Assert.AreSame(subscriber1, callBackRecorder[0]);
        }

        [TestMethod]
        public void OnRaiseAsync_CallsBack_Subscribers_WithSpecifiedEventData()
        {
            // arrange
            var target = new SelfCleanableEventHost<int>();
            var evnt = new AutoResetEvent(false);

            var expected = 138;
            Func<object, int, Task> eventHandler1 = async (s, actual) => await Task.Run(() => Assert.AreEqual(expected, actual));
            Func<object, int, Task> eventHandler2 = async (s, actual) => await Task.Run(() => Assert.AreEqual(expected, actual));
            Func<object, int, Task> eventHandler3 = async (s, actual) => await Task.Run(() => Assert.AreEqual(expected, actual));

            target.EventAsync += eventHandler1;
            target.EventAsync += eventHandler2;
            target.EventAsync += eventHandler3;

            // act
            var taskWhenAll = target.RaiseAsync(expected, expected);

            // assert
            taskWhenAll.Wait();
            Assert.AreEqual(TaskStatus.RanToCompletion, taskWhenAll.Status);
        }

        [TestMethod]
        public void OnRaise_CallsBack_AllAliveSubscribers_InTheOrderOfSubscription()
        {
            //arrange
            var callBackRecorder = new List<CallBackRecorder>();
            var target = new SelfCleanableEventHost<int>();
            var subscriber1 = new CallBackRecorder(callBackRecorder);
            var subscriber2 = new CallBackRecorder(callBackRecorder);
            target.Event += subscriber1.Handler;
            target.Event += subscriber2.Handler;
            //act
            target.Raise(0);
            //assert
            Assert.AreEqual(2, callBackRecorder.Count);
            Assert.AreSame(subscriber1, callBackRecorder[0]);
            Assert.AreSame(subscriber2, callBackRecorder[1]);
        }
        [TestMethod]
        public void OnRaise_CallsBack_SameSubscriber_AsManyTimesAsSubscribed()
        {
            //arrange
            var callBackRecorder = new List<CallBackRecorder>();
            var target = new SelfCleanableEventHost<int>();
            var subscriber1 = new CallBackRecorder(callBackRecorder);
            var subscriber2 = new CallBackRecorder(callBackRecorder);
            target.Event += subscriber1.Handler;
            target.Event += subscriber1.Handler;
            target.Event += subscriber2.Handler;
            target.Event += subscriber2.Handler;
            target.Event += subscriber2.Handler;
            //act
            target.Raise(0);
            //assert
            Assert.AreEqual(5, callBackRecorder.Count);
            Assert.AreSame(subscriber1, callBackRecorder[0]);
            Assert.AreSame(subscriber1, callBackRecorder[1]);
            Assert.AreSame(subscriber2, callBackRecorder[2]);
            Assert.AreSame(subscriber2, callBackRecorder[3]);
            Assert.AreSame(subscriber2, callBackRecorder[4]);
        }
        [TestMethod]
        public void OnRaise_DoesntCallBack_UnsubscribedInstances()
        {
            //arrange
            var callBackRecorder = new List<CallBackRecorder>();
            var target = new SelfCleanableEventHost<int>();
            var subscriber1 = new CallBackRecorder(callBackRecorder);
            var subscriber2 = new CallBackRecorder(callBackRecorder);
            target.Event += subscriber1.Handler;
            target.Event += subscriber1.Handler;

            target.Event += subscriber2.Handler;
            target.Event += subscriber2.Handler;
            target.Event += subscriber2.Handler;

            target.Event -= subscriber1.Handler;
            target.Event -= subscriber1.Handler;
            //act
            target.Raise(0);
            //assert
            Assert.AreEqual(3, callBackRecorder.Count);
            Assert.AreSame(subscriber2, callBackRecorder[0]);
            Assert.AreSame(subscriber2, callBackRecorder[1]);
            Assert.AreSame(subscriber2, callBackRecorder[2]);
        }
        [TestMethod]
        public void OnRaise_CallsBack_SubscribedInstance_AsManyTimes_AsSubscribed()
        {
            //arrange
            var callBackRecorder = new List<CallBackRecorder>();
            var target = new SelfCleanableEventHost<int>();
            var subscriber1 = new CallBackRecorder(callBackRecorder);
            var subscriber2 = new CallBackRecorder(callBackRecorder);
            target.Event += subscriber1.Handler;
            target.Event += subscriber1.Handler;

            target.Event += subscriber2.Handler;
            target.Event += subscriber2.Handler;
            target.Event += subscriber2.Handler;

            target.Event -= subscriber1.Handler;
            
            //act
            target.Raise(0);
            
            //assert
            Assert.AreEqual(4, callBackRecorder.Count);
            Assert.AreSame(subscriber1, callBackRecorder[0]);
            Assert.AreSame(subscriber2, callBackRecorder[1]);
            Assert.AreSame(subscriber2, callBackRecorder[2]);
            Assert.AreSame(subscriber2, callBackRecorder[3]);
        }
        [TestMethod]
        public void OnRaise_CallsBack_SubscribedInstance_WithPrivateCallback()
        {
            //arrange
            var callBackRecorder = new List<CallBackRecorder>();
            var target = new SelfCleanableEventHost<int>();
            var subscriber1 = new CallBackRecorder(callBackRecorder);
            subscriber1.SubscribePrivate(target);

            //act
            target.Raise(0);
            
            //assert
            Assert.AreEqual(1, callBackRecorder.Count);
            Assert.AreSame(subscriber1, callBackRecorder[0]);
        }
        [TestMethod]
        public void NativeEvent_IfExcessivelyUnsibscribed_CallsBack_AsManyTimes_AsResibscribed()
        {
            //arrange
            var callBackRecorder = new List<CallBackRecorder>();
            var target = new EventHost<int>();
            var subscriber1 = new CallBackRecorder(callBackRecorder);
            var subscriber2 = new CallBackRecorder(callBackRecorder);
            target.Event += subscriber1.Handler;
            target.Event += subscriber2.Handler;
            target.Event -= subscriber1.Handler;
            target.Event -= subscriber1.Handler;
            target.Event -= subscriber1.Handler;
            target.Event += subscriber1.Handler;
            //act
            target.Raise(0);
            //assert
            Assert.AreEqual(2, callBackRecorder.Count);
            Assert.AreSame(subscriber2, callBackRecorder[0]);
            Assert.AreSame(subscriber1, callBackRecorder[1]);
        }
        [TestMethod]
        public void OnRaise_CallsBack_SubscribedInstance_AsManyTimes_AsReSubscribed_InCaseOfExcessiveUnsubscribeOperations()
        {
            //arrange
            var callBackRecorder = new List<CallBackRecorder>();
            var target = new SelfCleanableEventHost<int>();
            var subscriber1 = new CallBackRecorder(callBackRecorder);
            var subscriber2 = new CallBackRecorder(callBackRecorder);
            target.Event += subscriber1.Handler;
            target.Event += subscriber1.Handler;

            target.Event += subscriber2.Handler;
            target.Event += subscriber2.Handler;
            target.Event += subscriber2.Handler;

            target.Event -= subscriber1.Handler;
            target.Event -= subscriber1.Handler;
            target.Event -= subscriber1.Handler;
            target.Event -= subscriber1.Handler;

            target.Event += subscriber1.Handler;
            
            //act
            target.Raise(0);
            
            //assert
            Assert.AreEqual(4, callBackRecorder.Count);
            Assert.AreSame(subscriber2, callBackRecorder[0]);
            Assert.AreSame(subscriber2, callBackRecorder[1]);
            Assert.AreSame(subscriber2, callBackRecorder[2]);
            Assert.AreSame(subscriber1, callBackRecorder[3]);

        }
        [TestMethod]
        public void OnRaise_CallsBack_Subscribers_WithSpecifiedEventData()
        {
            //arrange
            var callBackRecorder = new List<CallBackRecorder>();
            var argumentRecorder = new List<int>();
            var target = new SelfCleanableEventHost<int>();

            var subscriber1 = new CallBackRecorder(callBackRecorder, argumentRecorder);
            target.Event += subscriber1.Handler;
            target.Event += subscriber1.Handler;
            
            //act
            target.Raise(102);
            target.Raise(101);

            //assert
            Assert.AreEqual(4, callBackRecorder.Count);
            Assert.AreSame(subscriber1, callBackRecorder[0]);
            Assert.AreSame(subscriber1, callBackRecorder[1]);
            Assert.AreSame(subscriber1, callBackRecorder[2]);
            Assert.AreSame(subscriber1, callBackRecorder[3]);
            Assert.AreEqual(102, argumentRecorder[0]);
            Assert.AreEqual(102, argumentRecorder[1]);
            Assert.AreEqual(101, argumentRecorder[2]);
            Assert.AreEqual(101, argumentRecorder[3]);
        }
        [TestMethod]
        public void OnRaise_CallsBack_Subscribers_WithSpecifiedAenderAndEventData()
        {
            //arrange
            var callBackRecorder = new List<CallBackRecorder>();
            var argumentRecorder = new List<int>();
            var senderRecorder = new List<object>();
            var target = new SelfCleanableEventHost<int>();

            var subscriber1 = new CallBackRecorder(callBackRecorder, argumentRecorder, senderRecorder);
            target.Event += subscriber1.Handler;
            target.Event += subscriber1.Handler;
            
            //act
            target.Raise("sender1", 102);
            target.Raise("sender2", 101);

            //assert
            Assert.AreEqual(4, callBackRecorder.Count);
            Assert.AreSame(subscriber1, callBackRecorder[0]);
            Assert.AreSame(subscriber1, callBackRecorder[1]);
            Assert.AreSame(subscriber1, callBackRecorder[2]);
            Assert.AreSame(subscriber1, callBackRecorder[3]);
            Assert.AreEqual(102, argumentRecorder[0]);
            Assert.AreEqual(102, argumentRecorder[1]);
            Assert.AreEqual(101, argumentRecorder[2]);
            Assert.AreEqual(101, argumentRecorder[3]);
            Assert.AreEqual("sender1", senderRecorder[0]);
            Assert.AreEqual("sender1", senderRecorder[1]);
            Assert.AreEqual("sender2", senderRecorder[2]);
            Assert.AreEqual("sender2", senderRecorder[3]);
        }
        [TestMethod]
        [Ignore("Use the demo app vor checking this. Apparantly GC.Collect() here has no immediate effect.")]
        public void OnRaise_DoesntCallBack_DeadSubscribers_ClassMembers()
        {
            //arrange
            var callBackRecorder = new List<CallBackRecorder>();
            var target = new SelfCleanableEventHost<int>();
            int count = 0;
            target.Event += (s, arg) => count++;
            target.Event += _subscriber1.Handler;
            target.Event += _subscriber2.Handler;
            //act

            target.Raise(101);
            RemoveSubscriber(_subscriber2);
            GC.Collect();

            target.Raise(102);

            //assert
            Assert.AreEqual(3, _argumentRecorder.Count);
            Assert.AreEqual(101, _argumentRecorder[0]);
            Assert.AreEqual(101, _argumentRecorder[1]);
            Assert.AreEqual(102, _argumentRecorder[2]);
            Assert.AreEqual(2, count);
        }

        private void RemoveSubscriber(CallBackRecorder subscriber)
        {
            if (subscriber == this._subscriber1)
            {
                this._subscriber1 = null;
            }
            else
            if (subscriber == this._subscriber2)
            {
                this._subscriber2 = null;
            }
            GC.Collect();
        }

        [TestMethod]
        [Ignore("Use the demo app vor checking this. Apparantly GC.Collect() here has no immediate effect.")]
        public void OnRaise_DoesntCallBack_DeadSubscribers_LocalInstances()
        {
            //arrange
            var argumentRecorder = new List<int>();
            var target = new SelfCleanableEventHost<int>();
            int count = 0;
            EventHandler<int> locaMethod = (s, arg) => count++;
            target.Event += locaMethod;

            var subscriber1 = new CallBackRecorder(null, argumentRecorder);
            var subscriber2 = new CallBackRecorder(null, argumentRecorder);
            target.Event += subscriber1.Handler;
            target.Event += subscriber2.Handler;
            
            //act
            target.Raise(101);
            subscriber2 = null;
            GC.Collect();

            target.Raise(102);

            //assert
            Assert.AreEqual(3, argumentRecorder.Count);
            Assert.AreEqual(101, argumentRecorder[0]);
            Assert.AreEqual(101, argumentRecorder[1]);
            Assert.AreEqual(102, argumentRecorder[2]);
            Assert.AreEqual(2, count);
        }
        [TestMethod]
        public void OnRaise_CallsBack_StaticMethods()
        {
            //arrange
            var target = new SelfCleanableEventHost<int>();
            target.Event += StaticHandler;
            var oldCounter = _staticCouter;
            
            //act
            target.Raise(0);
            //assert
            var newCounter = _staticCouter;
            Assert.AreEqual(1, newCounter - oldCounter);
            
            //arrange
            target.Event -= StaticHandler;
            oldCounter = _staticCouter;
            
            //act
            target.Raise(0);
            
            //assert
            newCounter = _staticCouter;
            Assert.AreEqual(0, newCounter - oldCounter);
        }
        [TestMethod]
        public void OnRaiseAsync_CallsBack_StaticMethods()
        {
            //arrange
            var target = new SelfCleanableEventHost<int>();
            target.EventAsync += StaticHandlerAsync;
            var oldCounter = _staticCouter;

            //act
            target.Raise(0);
            //assert
            var newCounter = _staticCouter;
            Assert.AreEqual(1, newCounter - oldCounter);

            //arrange
            target.EventAsync -= StaticHandlerAsync;
            oldCounter = _staticCouter;

            //act
            target.RaiseAsync(0).Wait();

            //assert
            newCounter = _staticCouter;
            Assert.AreEqual(0, newCounter - oldCounter);
        }
        private static int _staticCouter;
        private static void StaticHandler(object sender, int args)
        {
            StaticHandlerAsync(sender, args).Wait();
        }
        private static Task StaticHandlerAsync(object sender, int args)
        {
            _staticCouter++;
            _sequenceRecorder.Add(_staticCouter);
            return Task.CompletedTask;
        }

        [TestMethod]
        public void OnRaise_CallsBack_StaticMethodsAndNonStaticMethods_InOrderOfSubscription()
        {
            //arrange
            var target = new SelfCleanableEventHost<int>();
            target.Event += StaticHandler;
            target.Event += (s, e) => _sequenceRecorder.Add(111);
            target.Event += StaticHandler;
            target.Event += (s, e) => _sequenceRecorder.Add(112);
            //act
            target.Raise(101);
            //assert
            Assert.AreEqual(4, _sequenceRecorder.Count);
            Assert.AreEqual(1, _sequenceRecorder[0]);
            Assert.AreEqual(111, _sequenceRecorder[1]);
            Assert.AreEqual(2, _sequenceRecorder[2]);
            Assert.AreEqual(112, _sequenceRecorder[3]);
        }
        [TestMethod]
        public void OnRaise_CallsBack_StaticMethodsAndNonStaticMethods_InOrderOfSubscription_ExceptUnsibscribed_StaticHandler()
        {
            //arrange
            var target = new SelfCleanableEventHost<int>();
            target.Event += StaticHandler;
            target.Event += (s, e) => _sequenceRecorder.Add(111);
            target.Event += StaticHandler;
            target.Event += (s, e) => _sequenceRecorder.Add(112);
            target.Event -= StaticHandler;
            
            //act
            target.Raise(101);
            
            //assert
            Assert.AreEqual(3, _sequenceRecorder.Count);
            Assert.AreEqual(1, _sequenceRecorder[0]);
            Assert.AreEqual(111, _sequenceRecorder[1]);
            Assert.AreEqual(112, _sequenceRecorder[2]);
        }
        [TestMethod]
        public void NativeEvent_CallsBack_StaticMethodsAndNonStaticMethods_InOrderOfSubscription_ExceptUnsibscribed_StaticHandler()
        {
            lock (this)
            {
                //arrange
                var target = new EventHost<int>();
                target.Event += StaticHandler;
                target.Event += (s, e) => _sequenceRecorder.Add(111);
                target.Event += StaticHandler;
                target.Event += (s, e) => _sequenceRecorder.Add(112);
                target.Event -= StaticHandler;
                //act
                target.Raise(101);
                //assert
                Assert.AreEqual(3, _sequenceRecorder.Count);
                Assert.AreEqual(1, _sequenceRecorder[0]);
                Assert.AreEqual(111, _sequenceRecorder[1]);
                Assert.AreEqual(112, _sequenceRecorder[2]);
            }
        }
        [TestMethod]
        public void OnRaise_CallsBack_StaticMethodsAndNonStaticMethods_InOrderOfSubscription_ExceptUnsibscribed_NonStaticHandler()
        {
            //arrange
            var target = new SelfCleanableEventHost<int>();
            EventHandler<int> action = (s, e) => _sequenceRecorder.Add(111);

            target.Event += action;
            target.Event += StaticHandler;
            target.Event += action;
            target.Event += StaticHandler;
            target.Event -= action;
            
            //act
            target.Raise(101);
            
            //assert
            Assert.AreEqual(3, _sequenceRecorder.Count);
            Assert.AreEqual(111, _sequenceRecorder[0]);
            Assert.AreEqual(1, _sequenceRecorder[1]);
            Assert.AreEqual(2, _sequenceRecorder[2]);
        }
        [TestMethod]
        public void NativeEvent_CallsBack_StaticMethodsAndNonStaticMethods_InOrderOfSubscription_ExceptUnsibscribed_NonStaticHandler()
        {
            lock (this)
            {
                //arrange
                var target = new EventHost<int>();
                EventHandler<int> action = (s, e) => _sequenceRecorder.Add(111);

                target.Event += action;
                target.Event += StaticHandler;
                target.Event += action;
                target.Event += StaticHandler;
                target.Event -= action;

                //act
                target.Raise(101);

                //assert
                Assert.AreEqual(3, _sequenceRecorder.Count);
                Assert.AreEqual(111, _sequenceRecorder[0]);
                Assert.AreEqual(1, _sequenceRecorder[1]);
                Assert.AreEqual(2, _sequenceRecorder[2]);
            }
        }
        [TestMethod]
        public void OnRaise_WithoutSender_UsesEventHost_AsSender()
        {
            //arrange
            var callBackSender = new List<object>();
            var target = new SelfCleanableEventHost<int>();
            var subscriber1 = new CallBackRecorder(null, null, callBackSender);
            var subscriber2 = new CallBackRecorder(null, null, callBackSender);
            target.Event += subscriber1.Handler;
            target.Event += subscriber2.Handler;
            
            //act
            target.Raise(0);
            
            //assert
            Assert.AreEqual(2, callBackSender.Count);
            Assert.AreSame(target, callBackSender[0]);
            Assert.AreSame(target, callBackSender[1]);
        }
        [TestMethod]
        public void OnRaise_WithSender_UsesSpecifiedInstance_AsSender()
        {
            //arrange
            var callBackSender = new List<object>();
            var target = new SelfCleanableEventHost<int>();
            var subscriber1 = new CallBackRecorder(null, null, callBackSender);
            var subscriber2 = new CallBackRecorder(null, null, callBackSender);
            target.Event += subscriber1.Handler;
            target.Event += subscriber2.Handler;
            
            //act
            target.Raise(this, 0);
            
            //assert
            Assert.AreEqual(2, callBackSender.Count);
            Assert.AreSame(this, callBackSender[0]);
            Assert.AreSame(this, callBackSender[1]);
        }
        [TestMethod]
        public void OnRaise_CallsAllElements_OfMulticastHandler_InCorrectOrder()
        {
            //arrange
            var callBackRecorder = new List<CallBackRecorder>();
            EventHandler<int> multiCast, handler1, handler2;
            var target = new SelfCleanableEventHost<int>();
            var subscriber1 = new CallBackRecorder(callBackRecorder);
            var subscriber2 = new CallBackRecorder(callBackRecorder);
            handler1 = subscriber1.Handler;
            handler2 = subscriber2.Handler;
            multiCast = handler1 + handler2;
            target.Event += multiCast;
            
            //act
            target.Raise(0);
            
            //assert
            Assert.AreEqual(2, callBackRecorder.Count);
            Assert.AreSame(subscriber1, callBackRecorder[0]);
            Assert.AreSame(subscriber2, callBackRecorder[1]);
        }
        [TestMethod]
        public void NativeEvent_CallsAllElements_OfMulticastHandler()
        {
            //arrange
            var callBackRecorder = new List<CallBackRecorder>();
            EventHandler<int> multiCast, handler1, handler2;
            var target = new EventHost<int>();
            var subscriber1 = new CallBackRecorder(callBackRecorder);
            var subscriber2 = new CallBackRecorder(callBackRecorder);
            handler1 = subscriber1.Handler;
            handler2 = subscriber2.Handler;
            multiCast = handler1 + handler2;
            target.Event += multiCast;
            //act
            target.Raise(0);
            //assert
            Assert.AreEqual(2, callBackRecorder.Count);
            Assert.AreSame(subscriber1, callBackRecorder[0]);
            Assert.AreSame(subscriber2, callBackRecorder[1]);
        }
        [TestMethod]
        public void OnUnsubscribing_MulticastHandler_RemovesAllElements_OfMulticastHandler()
        {
            //arrange
            var callBackRecorder = new List<CallBackRecorder>();
            EventHandler<int> multiCast, handler1, handler2;
            var target = new SelfCleanableEventHost<int>();
            var subscriber1 = new CallBackRecorder(callBackRecorder);
            var subscriber2 = new CallBackRecorder(callBackRecorder);
            handler1 = subscriber1.Handler;
            handler2 = subscriber2.Handler;
            multiCast = handler1 + handler2;
            target.Event += multiCast;
            target.Event -= multiCast;
            
            //act
            target.Raise(0);
            
            //assert
            Assert.AreEqual(0, callBackRecorder.Count);
        }
        [TestMethod]
        public void Onfire_CallsAllElements_OfMulticastHandler_ExceptUnsubscribed()
        {
            //arrange
            var callBackRecorder = new List<CallBackRecorder>();
            EventHandler<int> multiCast, handler1, handler2, handler3;
            var target = new SelfCleanableEventHost<int>();
            var subscriber1 = new CallBackRecorder(callBackRecorder);
            var subscriber2 = new CallBackRecorder(callBackRecorder);
            var subscriber3 = new CallBackRecorder(callBackRecorder);
            handler1 = subscriber1.Handler;
            handler2 = subscriber2.Handler;
            handler3 = subscriber3.Handler;
            multiCast = handler1 + handler2 + handler3;
            target.Event += multiCast;
            target.Event -= subscriber1.Handler;
            
            //act
            target.Raise(0);
            
            //assert
            Assert.AreEqual(2, callBackRecorder.Count);
            Assert.AreSame(subscriber2, callBackRecorder[0]);
            Assert.AreSame(subscriber3, callBackRecorder[1]);
        }
        [TestMethod]
        public void NativeEvent_CallsAllElements_OfMulticastHandler_ExceptUnsubscribed()
        {
            //arrange
            var callBackRecorder = new List<CallBackRecorder>();
            EventHandler<int> multiCast, handler1, handler2, handler3;
            var target = new EventHost<int>();
            var subscriber1 = new CallBackRecorder(callBackRecorder);
            var subscriber2 = new CallBackRecorder(callBackRecorder);
            var subscriber3 = new CallBackRecorder(callBackRecorder);
            handler1 = subscriber1.Handler;
            handler2 = subscriber2.Handler;
            handler3 = subscriber3.Handler;
            multiCast = handler1 + handler2 + handler3;
            target.Event += multiCast;
            target.Event -= subscriber1.Handler;
            //act
            target.Raise(0);
            //assert
            Assert.AreEqual(2, callBackRecorder.Count);
            Assert.AreSame(subscriber2, callBackRecorder[0]);
            Assert.AreSame(subscriber3, callBackRecorder[1]);
        }

        [TestMethod]
        public void OnRaise_CallsAllNestedEventHandlers()
        {
            //arrange
            var callBackRecorder = new List<string>();
            var subFromfunc = "sub from func";
            var nestedInvoked = "Nested invoke";
            var invoked = "Invoke";
            var target = new SelfCleanableEventHost<int>();
            Action<SelfCleanableEventHost<int>> subber = h =>
            {
                h.Event += (s, a) =>
                {
                    h.Event += (s1, a1) =>
                    {
                        callBackRecorder.Add(nestedInvoked);
                    };

                    callBackRecorder.Add(invoked);
                };
            };

            Func<Action<SelfCleanableEventHost<int>>> subberGenerator = () =>
            {
                return h =>
                {
                    h.Event += (s, a) => callBackRecorder.Add(subFromfunc);
                    subber(h);
                };
            };
            var secondSubber = subberGenerator();
            var thirdSubber = subberGenerator();

            secondSubber(target);
            thirdSubber(target);
            
            //act
            target.Raise(0);
            
            //assert
            Assert.AreEqual(4, callBackRecorder.Count);
            Assert.AreEqual(subFromfunc, callBackRecorder[0]);
            Assert.AreEqual(invoked, callBackRecorder[1]);
            Assert.AreEqual(subFromfunc, callBackRecorder[2]);
            Assert.AreEqual(invoked, callBackRecorder[3]);
            callBackRecorder.Clear();
            //act
            target.Raise(0);
            //assert
            Assert.AreEqual(6, callBackRecorder.Count);
            Assert.AreEqual(subFromfunc, callBackRecorder[0]);
            Assert.AreEqual(invoked, callBackRecorder[1]);
            Assert.AreEqual(subFromfunc, callBackRecorder[2]);
            Assert.AreEqual(invoked, callBackRecorder[3]);
            Assert.AreEqual(nestedInvoked, callBackRecorder[4]);
            Assert.AreEqual(nestedInvoked, callBackRecorder[5]);
        }
        [TestMethod]
        public void NativeEvent_CallsAllNestedEventHandlers()
        {
            //arrange
            var callBackRecorder = new List<string>();
            var subFromfunc = "sub from func";
            var nestedInvoked = "Nested invoke";
            var invoked = "Invoke";
            var target = new EventHost<int>();
            Action<EventHost<int>> subber = h =>
            {
                h.Event += (s, a) =>
                {
                    h.Event += (s1, a1) =>
                    {
                        callBackRecorder.Add(nestedInvoked);
                    };

                    callBackRecorder.Add(invoked);
                };
            };

            Func<Action<EventHost<int>>> subberGenerator = () =>
            {
                return h =>
                {
                    h.Event += (s, a) => callBackRecorder.Add(subFromfunc);
                    subber(h);
                };
            };
            var secondSubber = subberGenerator();
            var thirdSubber = subberGenerator();

            secondSubber(target);
            thirdSubber(target);
            //act
            target.Raise(0);
            //assert
            Assert.AreEqual(4, callBackRecorder.Count);
            Assert.AreEqual(subFromfunc, callBackRecorder[0]);
            Assert.AreEqual(invoked, callBackRecorder[1]);
            Assert.AreEqual(subFromfunc, callBackRecorder[2]);
            Assert.AreEqual(invoked, callBackRecorder[3]);
            callBackRecorder.Clear();
            //act
            target.Raise(0);
            //assert
            Assert.AreEqual(6, callBackRecorder.Count);
            Assert.AreEqual(subFromfunc, callBackRecorder[0]);
            Assert.AreEqual(invoked, callBackRecorder[1]);
            Assert.AreEqual(subFromfunc, callBackRecorder[2]);
            Assert.AreEqual(invoked, callBackRecorder[3]);
            Assert.AreEqual(nestedInvoked, callBackRecorder[4]);
            Assert.AreEqual(nestedInvoked, callBackRecorder[5]);
        }
        /// <summary>
        /// This test lasts a while (ca 10 s). 
        /// </summary>
        [TestMethod]
        public void Supports_Concurrent_Subscription_Unsubscription_Raise_InMultipleThreads()
        {
            //arrange
            var target = new SelfCleanableEventHost<string>();
            var random = new Random();
            const int maxWaitMilliseconds = 4;
            const int maxCount = 1600;
            const int maxSuperCount = 10;

            for (int j = 0; j < maxSuperCount; j++)
            {
                var recorderSubscribing = new List<string>();
                var recorderUnsubscribing = new List<string>();
                var recorderInvoking = new List<string>();
                var recorderTotal = new List<string>();
                var callBackRecorder = new List<string>();
                var invoked = 0;
                EventHandler<string> handler = (s, a) =>
                {
                    lock (recorderInvoking)
                        recorderInvoking.Add(a);
                    invoked++;
                };
                //act
                AsyncContext.Run(() =>
                {
                    Action<SelfCleanableEventHost<string>> subscriber = async h =>
                    {
                        await Task.Delay(random.Next(maxWaitMilliseconds))
                                                 .ContinueWith((_) =>
                                                 {
                                                     h.Event += handler;
                                                     var str = Thread.CurrentThread.ManagedThreadId.ToString();
                                                     lock (recorderSubscribing)
                                                         recorderSubscribing.Add(str);
                                                     lock (recorderTotal)
                                                         recorderTotal.Add(str);

                                                 }, TaskScheduler.Current);
                        await Task.Delay(random.Next(maxWaitMilliseconds))
                                                 .ContinueWith((_) =>
                                                 {
                                                     h.Event -= handler;
                                                     var str = Thread.CurrentThread.ManagedThreadId.ToString();
                                                     lock (recorderUnsubscribing)
                                                         recorderUnsubscribing.Add(str);
                                                     lock (recorderTotal)
                                                         recorderTotal.Add(str);
                                                 }, TaskScheduler.Current);
                    };
                    Action<SelfCleanableEventHost<string>> invoker = async h =>
                    {
                        await Task.Delay(random.Next(maxWaitMilliseconds))
                                                 .ContinueWith((_) =>
                                                 {
                                                     var str = Thread.CurrentThread.ManagedThreadId.ToString();
                                                     h.Raise(str);

                                                     lock (recorderTotal)
                                                         recorderTotal.Add(str);
                                                 }, TaskScheduler.Current);
                    };
                    for (int i = 0; i < maxCount; i++)
                    {
                        subscriber(target);
                        invoker(target);
                    }
                });
                //assert
                Assert.IsTrue(invoked > 0);

                Assert.AreEqual(maxCount, recorderSubscribing.Count);
                Assert.IsTrue(recorderSubscribing.Distinct().Any());

                Assert.AreEqual(maxCount, recorderUnsubscribing.Count);
                Assert.IsTrue(recorderUnsubscribing.Distinct().Any());

                Assert.IsTrue(recorderInvoking.Distinct().Any());
                Assert.IsTrue(recorderTotal.Distinct().Any());
            }
        }
        /// <summary>
        /// This test lasts a while (ca 10 s). 
        /// </summary>
        [TestMethod]
        public void Supports_Concurrent_Raise_Subscription_Recursive_Unsubscription_InMultipleThreads()
        {
            //arrange
            var target = new SelfCleanableEventHost<string>();
            var random = new Random();
            const int maxWaitMilliseconds = 4;
            const int maxCount = 1600;
            const int maxSuperCount = 10;

            for (int j = 0; j < maxSuperCount; j++)
            {
                var recorderSubscribing = new List<string>();
                var recorderUnsubscribing = new List<string>();
                var recorderInvoking = new List<string>();
                var recorderTotal = new List<string>();
                var callBackRecorder = new List<string>();
                var invoked = 0;
                EventHandler<string> handler = (s, a) =>
                {
                    lock (recorderInvoking)
                        recorderInvoking.Add(a);
                    invoked++;
                };
                EventHandler<string> superHandler = (s, a) =>
                {
                    handler(s, a);
                    target.Event -= handler;
                };
                //act
                AsyncContext.Run(() =>
                {
                    Action<SelfCleanableEventHost<string>> subscriber = async h =>
                    {
                        await Task.Delay(random.Next(maxWaitMilliseconds))
                                                 .ContinueWith((_) =>
                                                 {
                                                     h.Event += handler;
                                                     var str = Thread.CurrentThread.ManagedThreadId.ToString();
                                                     lock (recorderSubscribing)
                                                         recorderSubscribing.Add(str);
                                                     lock (recorderTotal)
                                                         recorderTotal.Add(str);

                                                 }, TaskScheduler.Current);
                        await Task.Delay(random.Next(maxWaitMilliseconds))
                                                 .ContinueWith((_) =>
                                                 {
                                                     h.Event -= handler;
                                                     var str = Thread.CurrentThread.ManagedThreadId.ToString();
                                                     lock (recorderUnsubscribing)
                                                         recorderUnsubscribing.Add(str);
                                                     lock (recorderTotal)
                                                         recorderTotal.Add(str);
                                                 }, TaskScheduler.Current);
                    };
                    Action<SelfCleanableEventHost<string>> invoker = async h =>
                    {
                        await Task.Delay(random.Next(maxWaitMilliseconds))
                                                 .ContinueWith((_) =>
                                                 {
                                                     var str = Thread.CurrentThread.ManagedThreadId.ToString();
                                                     h.Raise(str);

                                                     lock (recorderTotal)
                                                         recorderTotal.Add(str);
                                                 }, TaskScheduler.Current);
                    };
                    for (int i = 0; i < maxCount; i++)
                    {
                        subscriber(target);
                        invoker(target);
                    }
                });
                //assert
                Assert.IsTrue(invoked > 0);

                Assert.AreEqual(maxCount, recorderSubscribing.Count);
                Assert.IsTrue(recorderSubscribing.Distinct().Any());

                Assert.AreEqual(maxCount, recorderUnsubscribing.Count);
                Assert.IsTrue(recorderUnsubscribing.Distinct().Any());

                Assert.IsTrue(recorderInvoking.Distinct().Any());
                Assert.IsTrue(recorderTotal.Distinct().Any());
            }
        }
    }
}
