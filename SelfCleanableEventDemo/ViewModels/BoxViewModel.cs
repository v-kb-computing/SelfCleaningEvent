using System;
using System.Windows.Input;
using Utilities;

namespace SelfCleanableEventDemo.ViewModels
{
    /// <summary>
    /// Implements a short-life view model.
    /// For provocating memory leak, it subscrides for a long-live-item's event <see cref="MainViewModel.CallEveryOne"/>.
    /// </summary>
    public class BoxViewModel
    {
        private readonly byte[] memory = new byte[1000000];
        /// <summary>
        /// Occures on <see cref="RemoveMeCommand"/>
        /// </summary>
        public EventHandler<BoxViewModel> RemoveMe;

        /// <summary>
        /// Initializes an instance of <see cref="BoxViewModel"/>.
        /// </summary>
        /// <param name="mainViewModel">The parent (long-life) view model</param>
        public BoxViewModel(MainViewModel mainViewModel)
        {
            mainViewModel.CallEveryOne += CallMe;//memory leak provocator.

            this.RemoveMeCommand = new Command(_ => this.RemoveMe?.Invoke(this, this));
        }
        /// <summary>
        /// Raises <see cref="RemoveMe"/>.
        /// </summary>
        public ICommand RemoveMeCommand { get; }

        /// <summary>
        /// Gets or sets the flag indication whither this instance is a sibscriber of the self-cleanble event handler.
        /// </summary>
        public bool IsSelfCleaned { get; set; }

        /// <summary>
        /// Handles <see cref="MainViewModel.CallEveryOne"/> and increlents <see cref="MainViewModel.RespondingBoxes"/> by one.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void CallMe(object sender, MainViewModel e)
        {
            e.RespondingBoxes++;
        }
    }
}
