using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Windows.Threading;
using Utilities;

namespace AwaitableEventDemo.ViewModels
{
    /// <summary>
    /// Main view model class.
    /// <summary/>
    public class MainViewModel : NotifyPropetyChanged
    {
        #region Fields & Constants
        private SelfCleanableEventHost<EventArgs> callEveryOneEventHost = new SelfCleanableEventHost<EventArgs>();
        #endregion
        /// <summary>
        /// Initializes an instance of <see cref="MainViewModel"/>.
        /// This instance is created in App.xaml.
        /// </summary>
        public MainViewModel()
        {
            this.Boxes = new ObservableCollection<BoxViewModelBase>();

            this.AddBoxCommand              = new Command(_ => OnAddBox());
            this.AddAsyncBoxCommand         = new Command(_ => OnAddAsyncBox());

            this.CallEveryOneCommand        = new Command( _=> OnCallEveryOne());
            this.CallEveryOneAsyncCommand   = new Command( _=> OnCallEveryOneAsync());

            this.ClearAllCommand            = new Command(_ => OnClearAll());
        }

        #region Events
        /// <summary>
        /// Occurs just before raising <see cref="CallEveryOneAsync"/> or <see cref="CallEveryOne"/>.
        /// </summary>
        public event EventHandler<EventArgs> StartCall;
        /// <summary>
        /// Occurs after returning from invocation of <see cref="CallEveryOneAsync"/> or <see cref="CallEveryOne"/>.
        /// </summary>
        public event EventHandler<EventArgs> EndCall;
        /// <summary>
        /// The event occures on <see cref="CallEveryOneCommand"/>.
        /// </summary>
        public event EventHandler<EventArgs> CallEveryOne
        {
            add
            {
                this.callEveryOneEventHost.Event += value;
            }
            remove 
            {
                this.callEveryOneEventHost.Event -= value;
            }
        }
        /// <summary>
        /// The event occures on <see cref="CallEveryOneAsyncCommand"/>.
        /// </summary>
        public event Func<object, EventArgs, Task> CallEveryOneAsync
        {
            add
            {
                this.callEveryOneEventHost.EventAsync += value;
            }
            remove 
            {
                this.callEveryOneEventHost.EventAsync -= value;
            }
        }
        #endregion

        #region Commands
        /// <summary>
        /// Adds a new instance of <see cref="BoxViewModel"/> with a synchronous event handler to <see cref="Boxes"/>.
        /// </summary>
        public ICommand AddBoxCommand { get; }

        /// <summary>
        /// Adds a new instance of <see cref="BoxViewModel"/> with an asynchronous event handler to <see cref="Boxes"/>.
        /// </summary>
        public ICommand AddAsyncBoxCommand { get; }

        /// <summary>
        /// Raises <see cref="CallEveryOne"/>.
        /// </summary>
        public ICommand CallEveryOneCommand { get; }

        /// <summary>
        /// Raises <see cref="CallEveryOneAsync"/>.
        /// </summary>
        public ICommand CallEveryOneAsyncCommand { get; }

        /// <summary>
        /// Clears all boxes.
        /// </summary>
        public ICommand ClearAllCommand { get; }
        #endregion

        #region Properties
        /// <summary>
        /// Short-life view models
        /// </summary>
        public ObservableCollection<BoxViewModelBase> Boxes { get; }

        #endregion

        #region Methods
        private void OnAddBox()
        {
            this.Boxes.Add(new BoxViewModelSync(this));
        }
        private void OnAddAsyncBox()
        {
            this.Boxes.Add(new BoxViewModelAsync(this));
        }

        private void OnCallEveryOne()
        {
            ResetBoxes();
            Task.Run(() =>
            {
                this.StartCall?.Invoke(this, EventArgs.Empty);

                this.callEveryOneEventHost.Raise(EventArgs.Empty);

                this.EndCall?.Invoke(this, EventArgs.Empty);

            });
        }

        private void OnCallEveryOneAsync()
        {
            ResetBoxes();
            Task.Run(() =>
            {
                this.StartCall?.Invoke(this, EventArgs.Empty);

                //This is intended as a demo objective.
                #pragma warning disable CS4014 // Because this call is not awaited, execution of the current method continues before the call is completed
                this.callEveryOneEventHost.RaiseAsync(EventArgs.Empty);
                #pragma warning restore CS4014 // Because this call is not awaited, execution of the current method continues before the call is completed

                this.EndCall?.Invoke(this, EventArgs.Empty);
            });
        }

        private void OnClearAll()
        {
            this.callEveryOneEventHost = new SelfCleanableEventHost<EventArgs>();
            this.Boxes.Clear();
        }
        private void ResetBoxes()
        {
            foreach (var box in this.Boxes)
            {
                box.ResponsePropgress = 0;
            }
        }
        #endregion

    }
}
