using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using Utilities;

namespace SelfCleanableEventDemo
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
    public class MainViewModel : INotifyPropertyChanged
    {
        #region Fields & Constants
        private int respondingBoxes;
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

            this.AddBoxCommand = new Command(_ => OnAddBox());
            this.CallEveryOneCommand = new Command(_ => OnCallEveryOne());
            this.ClearAllCommand = new Command(_ => OnClearAll());
        }
        #endregion

        #region Events
        /// <summary>
        /// Occures to indicated that a property of this instance has changed.
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged;
        /// <summary>
        /// The memory leak provocator. Short-life instances of <see cref="BoxViewModel"/> subcride for this event and never unsubscribe.
        /// The event occures on <see cref="CallEveryOneCommand"/> and reslts in counting all its subscribers (including "dead" ones)
        /// in <see cref="RespondingBoxes"/>.
        /// </summary>
        public event EventHandler<MainViewModel> CallEveryOne
        {
            add
            {
                if (this.IsSelfCleanable)
                {
                    this.callEveryOneEventHost.Event += value;
                }
                else
                {
                    this.callEveryOneNativeEventHost.Event += value;
                }
            }
            remove //never called
            {
                this.callEveryOneEventHost.Event -= value;
                this.callEveryOneNativeEventHost.Event -= value;
            }
        }
        #endregion

        #region Commands
        /// <summary>
        /// Adds a new instance of <see cref="BoxViewModel"/> to <see cref="Boxes"/>.
        /// </summary>
        public ICommand AddBoxCommand { get; }

        /// <summary>
        /// Raises <see cref="CallEveryOne"/>.
        /// </summary>
        public ICommand CallEveryOneCommand { get; }

        /// <summary>
        /// Clears all boxes and event handlers.
        /// </summary>
        public ICommand ClearAllCommand { get; }
        #endregion

        #region Properties
        /// <summary>
        /// Gets or sets the flag indicating that the sel-cleanable event handler is used
        /// </summary>
        public bool IsSelfCleanable
        {
            get => this.isSelfCleanable;
            set
            {
                this.isSelfCleanable = value;
                this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsSelfCleanable)));
            }
        }
        /// <summary>
        /// Gets or sets the number of instances, responding to <see cref="CallEveryOne"/> event.
        /// </summary>
        public int RespondingBoxes
        {
            get => this.respondingBoxes;
            set
            {
                this.respondingBoxes = value;
                this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(RespondingBoxes)));
            }
        }
        /// <summary>
        /// Short-life view models
        /// </summary>
        public ObservableCollection<BoxViewModel> Boxes { get; }
        #endregion

        #region Methods
        private void OnAddBox()
        {
            var newBox = new BoxViewModel(this) { IsSelfCleaned = IsSelfCleanable };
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
            this.callEveryOneEventHost.Raise(this);
            this.callEveryOneNativeEventHost.Raise(this);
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
