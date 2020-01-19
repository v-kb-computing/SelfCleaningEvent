using System;
using System.Threading.Tasks;

namespace AwaitableEventDemo.ViewModels
{
    /// <summary>
    /// View model with a synchronous callback for <see cref="MainViewModel.CallEveryOneAsync"/>
    /// </summary>
    public class BoxViewModelAsync : BoxViewModelBase
    {
        #region Constructor
        /// <summary>
        /// Initializes an inctance of <see cref="BoxViewModelAsync"/>
        /// </summary>
        public BoxViewModelAsync(MainViewModel parent)
        {
            parent.CallEveryOneAsync += this.CallbackAsync;
        }
        #endregion

        #region Methods
        private async Task CallbackAsync(object sender, EventArgs arg)
        {
            await Task.Run(() => this.Callback(sender, arg));
        }
        #endregion
    }
}
