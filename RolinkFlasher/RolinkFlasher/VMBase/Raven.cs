using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace MVVM.VMBase
{
    public class Raven
    {
        #region members
        Messenger messenger = new Messenger();
        static Raven instance = new Raven();
        private Raven() { }
        public static Raven Instance { get { return instance; } }
        #endregion

        #region methods
        public void Register(string message, Action callback)
        {
            messenger.Register(message, callback);
        }
        public void Register<T>(string message, Action<T> callback)
        {
            messenger.Register(message, callback);
        }

        public void Notify(string message)
        {
            messenger.NotifyColleagues(message);
        }

        public void Notify(string message, object parameter)
        {
            messenger.NotifyColleagues(message, parameter);
        }
        #endregion
    }
}
