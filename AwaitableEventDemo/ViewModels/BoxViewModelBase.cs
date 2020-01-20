using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using Utilities;

namespace AwaitableEventDemo.ViewModels
{
    /// <summary>
    /// Base view model that processes the main-vwindow calls.
    /// </summary>
    public class BoxViewModelBase : NotifyPropetyChanged
    {
        #region Fields & Constants
        private int responsePropgress;
        private double completeness;
        private readonly AutoResetEvent autoEvent;
        #endregion

        #region Constructor
        /// <summary>
        /// Initializes an inctance of <see cref="BoxViewModelBase"/>
        /// </summary>
        public BoxViewModelBase()
        {
            this.autoEvent = new AutoResetEvent(false);
        }
        #endregion

        #region Events
        /// <summary>
        /// Occurs at the beginning of <see cref="Callback(object, EventArgs)"/>.
        /// </summary>
        public event EventHandler StartResponse;
        /// <summary>
        /// Occurs when the response is ended.
        /// </summary>
        public event EventHandler EndResponse;
        #endregion

        #region Properties
        /// <summary>
        /// Gets or sets the response progress indicator
        /// </summary>
        public int ResponsePropgress 
        { 
            get => this.responsePropgress;
            set
            {
                this.SetProperty(ref this.responsePropgress, value);
                this.Completeness = (double)this.ResponsePropgress / this.ResponseMaxCount;
                if ( this.ResponsePropgress >= this.ResponseMaxCount)
                {
                    this.EndResponse?.Invoke(this, EventArgs.Empty);
                    this.autoEvent.Set();
                }
            }
        }
        /// <summary>
        /// Gets or sets normalized progress indicator
        /// </summary>
        public double Completeness
        {
            get => this.completeness;
            set => this.SetProperty(ref this.completeness, value);
        }

        /// <summary>
        /// Gets the responce progress coounter limit
        /// </summary>
        public int ResponseMaxCount { get; } = 30;
        #endregion

        #region Methods
        /// <summary>
        /// Initiates the call-response by raising <see cref="StartResponse"/> and waits until 
        /// <see cref="ResponsePropgress"/> reaches <see cref="ResponseMaxCount"/>.
        /// </summary>
        /// <remarks>
        /// Obviously, the subscriber of <see cref="StartResponse"/> should act in a different thread,
        /// otherwise a deadclock will be created.
        /// </remarks>
        /// <param name="sender"></param>
        /// <param name="arg"></param>
        protected void Callback(object sender, EventArgs arg)
        {
            this.ResponsePropgress = 0;
            this.StartResponse?.Invoke(this, EventArgs.Empty);
            this.autoEvent.WaitOne();
        }
        #endregion
    }
}
