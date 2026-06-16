using System;
using System.Windows.Input;

using Utilities;

namespace SelfCleanableEventDemo.ViewModels
{
    /// <summary>
    /// Implements a short-life view model.
    /// For provocating memory leak, it subscrides for a long-live-item's event <see cref="MainViewModel.CallEveryOneSelfCleanable"/>.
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
        public BoxViewModel(MainViewModel mainViewModel, bool selfCleanable)
        {
            if (selfCleanable)
            {
                mainViewModel.CallEveryOneSelfCleanable += CallMe;//memory leak provocator.
            }
            else
            {
                mainViewModel.CallEveryOneNative += CallMe;//memory leak provocator.
            }
            this.IsSelfCleaned = selfCleanable;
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
        /// Handles <see cref="MainViewModel.CallEveryOneSelfCleanable"/> and increlents <see cref="MainViewModel.RespondingBoxes"/> by one.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void CallMe(object sender, MainViewModel e)
        {
            e.RespondingBoxes++;
            if (!e.Boxes.Contains(this))
            {
                e.DeadBoxes++;
            }
        }
    }
}
