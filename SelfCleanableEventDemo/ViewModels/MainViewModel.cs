using System;
using System.Collections.ObjectModel;
using System.Windows.Input;
using Utilities;

namespace SelfCleanableEventDemo.ViewModels
{
    /// <summary>
    /// Main view model class.
    /// It implementes a classical meamory leak pattern: 
    /// short-live items in <see cref="Boxes"/> subscribe 
    /// for an event a long-life item <see cref="MainViewModel"/> exposes.
    /// If using the native event handler, this leads to keeping strong references of the short-life items within the event handler, 
    /// thus preventing them to be geberge-collected. 
    /// On the conttrary, the self-cleanable event handler doesn't register the subscribers's strong references,
    /// so they can be gabarge-collected without having been programmatically unsubscribed. 
    /// </summary>
    public class MainViewModel : NotifyPropetyChanged
    {
        #region Fields & Constants
        private int respondingBoxes;
        private int deadBoxes;
        private SelfCleanableEventHost<MainViewModel> callEveryOneEventHost = new SelfCleanableEventHost<MainViewModel>();
        private NativeEventHost<MainViewModel> callEveryOneNativeEventHost = new NativeEventHost<MainViewModel>();
        private bool isSelfCleanable = true;
        #endregion

        #region Constructor
        /// <summary>
        /// Initializes an instance of <see cref="MainViewModel"/>.
        /// This instance is created in App.xaml.
        /// </summary>
        public MainViewModel()
        {
            this.Boxes = new ObservableCollection<BoxViewModel>();

            this.AddBoxCommand          = new Command(_ => OnAddBox(false));
            this.AddAsyncBoxCommand     = new Command(_ => OnAddBox(true));
            this.CallEveryOneCommand    = new Command(_ => OnCallEveryOne());
            this.ClearAllCommand        = new Command(_ => OnClearAll());
        }
        #endregion

        #region Events
        /// <summary>
        /// The memory leak provocator. Short-life instances of <see cref="BoxViewModel"/> subcride for this event and never unsubscribe.
        /// The event occures on <see cref="CallEveryOneCommand"/> and reslts in counting all its subscribers (including "dead" ones)
        /// in <see cref="RespondingBoxes"/>.
        /// </summary>
        public event EventHandler<MainViewModel> CallEveryOneSelfCleanable
        {
            add
            {
                this.callEveryOneEventHost.Event += value;
            }
            remove //never called
            {
                this.callEveryOneEventHost.Event -= value;
            }
        }
        /// <summary>
        /// The memory leak provocator. Short-life instances of <see cref="BoxViewModel"/> subcride for this event and never unsubscribe.
        /// The event occures on <see cref="CallEveryOneCommand"/> and reslts in counting all its subscribers (including "dead" ones)
        /// in <see cref="RespondingBoxes"/>.
        /// </summary>
        public event EventHandler<MainViewModel> CallEveryOneNative
        {
            add
            {
                this.callEveryOneNativeEventHost.Event += value;
            }
            remove //never called
            {
                this.callEveryOneNativeEventHost.Event -= value;
            }
        }
        /// <summary>
        /// Accures after invocation of <see cref="CallEveryOneNative"/> and <see cref="CallEveryOneSelfCleanable"/>.
        /// </summary>
        public event EventHandler<MainViewModel> CallEnded;
    #endregion

        #region Commands
        /// <summary>
        /// Adds a new instance of <see cref="BoxViewModel"/> to <see cref="Boxes"/>.
        /// </summary>
        public ICommand AddBoxCommand { get; }

        /// <summary>
        /// Adds a new instance of <see cref="BoxViewModel"/> to <see cref="Boxes"/>.
        /// </summary>
        public ICommand AddAsyncBoxCommand { get; }

        /// <summary>
        /// Raises <see cref="CallEveryOneSelfCleanable"/>.
        /// </summary>
        public ICommand CallEveryOneCommand { get; }

        /// <summary>
        /// Clears all boxes and event handlers.
        /// </summary>
        public ICommand ClearAllCommand { get; }
        #endregion

        #region Properties
        /// <summary>
        /// Gets or sets the number of instances, responding to <see cref="CallEveryOneSelfCleanable"/>  and <see cref="CallEveryOneNative"/> events.
        /// </summary>
        public int RespondingBoxes
        {
            get => this.respondingBoxes;
            set => this.SetProperty(ref this.respondingBoxes, value);
        }
        /// <summary>
        /// Gets or sets the number of instances, responding to <see cref="CallEveryOneSelfCleanable"/> and <see cref="CallEveryOneNative"/> events.
        /// which are not supposet to.
        /// </summary>
        public int DeadBoxes
        {
            get => this.deadBoxes;
            set => this.SetProperty(ref this.deadBoxes, value);
        }
        /// <summary>
        /// Short-life view models
        /// </summary>
        public ObservableCollection<BoxViewModel> Boxes { get; }
        #endregion

        #region Methods
        private void OnAddBox(bool isSelfCleanable)
        {
            var newBox = new BoxViewModel(this, isSelfCleanable) ;
            newBox.RemoveMe += (s, e) =>
            {
                this.Boxes.Remove(e);
                GC.Collect();//this is a memory leak demostrator, that's why
            };

            this.Boxes.Add(newBox);
        }

        private void OnCallEveryOne()
        {
            GC.Collect();//this is a memory leak demostrator, that's why
            this.RespondingBoxes = 0;
            this.DeadBoxes = 0;
            this.callEveryOneEventHost.Raise(this);
            this.callEveryOneNativeEventHost.Raise(this);
            this.CallEnded?.Invoke(this, this);
        }

        private void OnClearAll()
        {
            this.callEveryOneEventHost = new SelfCleanableEventHost<MainViewModel>();
            this.callEveryOneNativeEventHost = new NativeEventHost<MainViewModel>();

            this.Boxes.Clear();
            OnCallEveryOne();
        }
        #endregion
    }
}
