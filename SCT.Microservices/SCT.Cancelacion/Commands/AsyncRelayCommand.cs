using System;
using System.Threading.Tasks;
using System.Windows.Input;

namespace SCT.Cancelacion.Commands
{
    internal class AsyncRelayCommand : ICommand
    {
        private readonly Func<Task> _execute;
        private readonly Func<object, bool> _canExecute;
        private bool _isExecuting;
        private bool _isRunning;

        public AsyncRelayCommand(Func<Task> execute, Func<object, bool> canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        public bool CanExecute(object parameter) => _isRunning ? !_isExecuting : _canExecute?.Invoke(parameter) ?? true;

        public async void Execute(object parameter)
        {
            _isRunning = true;
            _isExecuting = true;
            RaiseCanExecuteChanged();
            await _execute();
            _isExecuting = false;
            RaiseCanExecuteChanged();
            _isRunning = false;
        }

        public event EventHandler CanExecuteChanged;
        public void RaiseCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }
}
