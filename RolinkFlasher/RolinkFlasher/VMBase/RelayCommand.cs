using System;
using System.Diagnostics;
using System.Windows.Input;

namespace MVVM.VMBase
{
    public class RelayCommand : ICommand
    {
        #region Members
        readonly Func<Boolean> _canExecute;
        readonly Action _execute;
        readonly Action<object> _action_1;
        #endregion

        #region Constructors
        public RelayCommand(Action execute)
            : this(execute, null)
        {
        }

        public RelayCommand(Action<object> action_1) : this(action_1, null)
        {

        }

        public RelayCommand(Action<object> _action_1, Func<Boolean> canExecute)
        {
            if (_action_1 == null)
                throw new ArgumentNullException("execute");
            this._action_1 = _action_1;
            _canExecute = canExecute;
        }

        public RelayCommand(Action execute, Func<Boolean> canExecute)
        {
            if (execute == null)
                throw new ArgumentNullException("execute");
            _execute = execute;
            _canExecute = canExecute;
        }
        #endregion

        #region ICommand Members
        public event EventHandler CanExecuteChanged
        {
            add
            {

                if (_canExecute != null)
                    CommandManager.RequerySuggested += value;
            }
            remove
            {

                if (_canExecute != null)
                    CommandManager.RequerySuggested -= value;
            }
        }

        [DebuggerStepThrough]
        public Boolean CanExecute(Object parameter)
        {
            return _canExecute == null ? true : _canExecute();
        }

        public void Execute(Object parameter)
        {
            _execute?.Invoke();
            _action_1?.Invoke(parameter);
        }
        #endregion
    }
    
}
