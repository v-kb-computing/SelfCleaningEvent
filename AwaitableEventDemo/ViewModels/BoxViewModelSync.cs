using System;

namespace AwaitableEventDemo.ViewModels
{
    /// <summary>
    /// View model with a synchronous callback for <see cref="MainViewModel.CallEveryOne"/>
    /// </summary>
    public class BoxViewModelSync : BoxViewModelBase
    {
        #region Constructor
        /// <summary>
        /// Initializes an inctance of <see cref="BoxViewModelSync"/>
        /// </summary>
        public BoxViewModelSync(MainViewModel parent)
        {
            parent.CallEveryOne += this.CallbackSync;
        }
        #endregion

        #region Methods
        private void CallbackSync(object sender, EventArgs arg)
        {
            this.Callback(sender, arg);
        }
        #endregion
    }
}
