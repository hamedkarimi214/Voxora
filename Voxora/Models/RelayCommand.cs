using System.Windows.Input;

namespace Voxora.Models
{
    /// <summary>
    /// Provides an implementation of the <see cref="ICommand"/> interface that relays its execution and validation logic to delegates.
    /// </summary>
    public class RelayCommand : ICommand
    {
        /// <summary>
        /// The delegate used to determine whether the command can execute.
        /// </summary>
        private readonly Func<bool>? _canExecute;

        /// <summary>
        /// The delegate to invoke when the command is executed.
        /// </summary>
        private readonly Action _execute;

        /// <summary>
        /// Occurs when changes occur that affect whether or not the command should execute.
        /// </summary>
        public event EventHandler? CanExecuteChanged;

        /// <summary>
        /// Initializes a new instance of the <see cref="RelayCommand"/> class that can always execute.
        /// </summary>
        /// <param name="execute">The action to execute when the command is invoked.</param>
        public RelayCommand(Action execute)
        {
            _execute = execute;
            _canExecute = null;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RelayCommand"/> class with a condition determining whether it can execute.
        /// </summary>
        /// <param name="execute">The action to execute when the command is invoked.</param>
        /// <param name="canExecute">The function that determines whether the command can execute.</param>
        public RelayCommand(Action execute, Func<bool> canExecute)
        {
            _execute = execute;
            _canExecute = canExecute;
        }

        /// <summary>
        /// Determines whether the command can execute in its current state.
        /// </summary>
        /// <param name="parameter">Data used by the command (not used in this parameterless implementation).</param>
        /// <returns><see langword="true"/> if the command can execute; otherwise, <see langword="false"/>.</returns>
        public bool CanExecute(object? parameter)
        {
            return _canExecute?.Invoke() ?? true;
        }

        /// <summary>
        /// Executes the action associated with this command.
        /// </summary>
        /// <param name="parameter">Data used by the command (not used in this parameterless implementation).</param>
        public void Execute(object? parameter)
        {
            _execute();
        }
    }
}