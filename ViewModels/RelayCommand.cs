using System;
using System.Windows.Input;

namespace GameWPF.ViewModels
{
    public class RelayCommand : ICommand
    {
        private readonly Action _execute;
        private readonly Func<bool> _canExecute;

        public RelayCommand(Action execute, Func<bool> canExecute = null)
        {
            _execute = execute;
            _canExecute = canExecute;
        }

        public bool CanExecute(object p) { return _canExecute == null || _canExecute(); }

        public void Execute(object p) { _execute(); }

        // ЭТА ЧАСТЬ КРИТИЧЕСКИ ВАЖНА ДЛЯ ОБНОВЛЕНИЯ КНОПОК
        public event EventHandler CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }
    }

    public class RelayCommand<T> : ICommand
    {
        private readonly Action<T> _execute;
        private readonly Func<T, bool> _canExecute;

        public RelayCommand(Action<T> execute, Func<T, bool> canExecute = null)
        {
            _execute = execute;
            _canExecute = canExecute;
        }

        public bool CanExecute(object p)
        {
            if (_canExecute == null) return true;
            if (p is T t) return _canExecute(t);
            return p == null && !typeof(T).IsValueType && _canExecute(default(T));
        }

        public void Execute(object p)
        {
            if (p is T t) _execute(t);
            else if (p == null && !typeof(T).IsValueType) _execute(default(T));
        }

        public event EventHandler CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }
    }
}