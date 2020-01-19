using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Utilities
{
    /// <summary>
    /// A simple implementation of <see cref="ICommand"/>
    /// </summary>
    public class Command : ICommand
    {
        #region Fields & constants
        private readonly Action<object> execute;
        private readonly Func<object, bool> canExecute;
        #endregion

        #region Constructor
        /// <summary>
        /// Initializes and instance of <see cref="Command"/>.
        /// <see cref="CanExecute(object)"/> always returns <c>true</c>.
        /// </summary>
        /// <param name="onExecuteMethod">The callback of <see cref="Execute(object)"/></param>.
        public Command(Action<object> onExecuteMethod)
        {
            this.execute = onExecuteMethod;
            this.canExecute = _ => true;
        }

        /// <summary>
        /// Initializes and instance of <see cref="Command"/>.
        /// </summary>
        /// <param name="onExecuteMethod">   The callback of <see cref="Execute(object)"/></param>.
        /// <param name="onCanExecuteMethod">The callback of <see cref="CanExecute(object)(object)"/></param>.
        public Command(Action<object> onExecuteMethod, Func<object, bool> onCanExecuteMethod)
        {
            this.execute = onExecuteMethod;
            this.canExecute = onCanExecuteMethod;
        }
        #endregion

        #region ICommand Members

        ///  <inheritdoc/>
        public event EventHandler CanExecuteChanged;

        ///  <inheritdoc/>
        public bool CanExecute(object parameter)
        {
            return this.canExecute.Invoke(parameter);
        }

        ///  <inheritdoc/>
        public void Execute(object parameter)
        {
            this.execute.Invoke(parameter);
        }
        /// <summary>
        /// Raises <see cref="CanExecuteChanged"/>.
        /// </summary>
        public void RaiseCanExecuteChanged()
        {
            this.CanExecuteChanged?.Invoke(this, EventArgs.Empty);
        }

        #endregion
    }

}
