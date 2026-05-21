using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;
using MVVM.VMBase;
using QFILNET;
using X55Flasher.Views;

namespace X55Flasher.VMs
{
    class WorkSpaceVM : ViewModelBase
    {
        #region ctor
        private WorkSpaceVM()
        {
            DLMgr.Instance.DeviceAdded += Instance_DeviceAdded;
            DLMgr.Instance.DeviceRemoved += Instance_DeviceRemoved;
            DLMgr.Instance.Initialize();
            DLMgr.Instance.StartWatching();
        }
        static WorkSpaceVM instance = new WorkSpaceVM();
        public static WorkSpaceVM Instance { get { return instance; } }
        #endregion

        #region props
        public Window BindingView { get; set; }

        DLThreadVM dlThreadVM_1 = new DLThreadVM();
        public DLThreadVM DLThreadVM_1
        {
            get { return dlThreadVM_1; }
        }

        DLThreadVM dlThreadVM_2 = new DLThreadVM();
        public DLThreadVM DLThreadVM_2
        {
            get { return dlThreadVM_2; }
        }

        DLThreadVM dlThreadVM_3 = new DLThreadVM();
        public DLThreadVM DLThreadVM_3
        {
            get { return dlThreadVM_3; }
        }

        DLThreadVM dlThreadVM_4 = new DLThreadVM();
        public DLThreadVM DLThreadVM_4
        {
            get { return dlThreadVM_4; }
        }

        DLThreadVM dlThreadVM_5 = new DLThreadVM();
        public DLThreadVM DLThreadVM_5
        {
            get { return dlThreadVM_5; }
        }

        DLThreadVM dlThreadVM_6 = new DLThreadVM();
        public DLThreadVM DLThreadVM_6
        {
            get { return dlThreadVM_6; }
        }

        DLThreadVM dlThreadVM_7 = new DLThreadVM();
        public DLThreadVM DLThreadVM_7
        {
            get { return dlThreadVM_7; }
        }

        DLThreadVM dlThreadVM_8 = new DLThreadVM();
        public DLThreadVM DLThreadVM_8
        {
            get { return dlThreadVM_8; }
        }

        Dispatcher uidispatcher;
        public Dispatcher UIDispatcher
        {
            get { return uidispatcher; }
            set
            {
                uidispatcher = value;
                this.DLThreadVM_1.UIDispacher = uidispatcher;
                this.DLThreadVM_2.UIDispacher = uidispatcher;
                this.DLThreadVM_3.UIDispacher = uidispatcher;
                this.DLThreadVM_4.UIDispacher = uidispatcher;
                this.DLThreadVM_5.UIDispacher = uidispatcher;
                this.DLThreadVM_6.UIDispacher = uidispatcher;
                this.DLThreadVM_7.UIDispacher = uidispatcher;
                this.DLThreadVM_8.UIDispacher = uidispatcher;
            }

        }

        public string DLMethod
        {
            get
            {
                if (DLMgr.Instance.DLMethod == QFILNET.DLMethod.FullErase)
                {
                    return "全擦模式,谨慎操作!";
                }
                else
                {
                    return "升级模式";
                }
            }
        }

        public string DLMethodColor
        {
            get
            {
                if(DLMgr.Instance.DLMethod == QFILNET.DLMethod.FullErase)
                {
                    return "Red";
                }
                return "LightBlue";
            }
        }

        public string SWPath
        {
            get
            {
                return DLMgr.Instance.VersionPath;
            }
        }
        #endregion

        #region commands
        RelayCommand enterSettingsCommand;
        public ICommand EnterSettingsCommand
        {
            get
            {
                return enterSettingsCommand ??(enterSettingsCommand = new RelayCommand(OnEnterSettings, CanEnterSettings));
            }
        }

        void OnEnterSettings()
        {
            SettingsView view = new SettingsView();
            view.Owner = BindingView;
            view.DataContext = new SettingsVM();
            view.Closing += View_Closing;
            view.ShowDialog();
        }

        bool CanEnterSettings()
        {
            return !DLMgr.Instance.IsRunning;
        }

        private void View_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            DLMgr.Instance.LoadConfig();
            NotifyPropertyChanged("DLMethod");
            NotifyPropertyChanged("DLMethodColor");
            NotifyPropertyChanged("SWPath");
        }

        RelayCommand startAllCommand;
        public ICommand StartAllCommand
        {
            get
            {
                if (startAllCommand == null)
                {
                    startAllCommand = new RelayCommand(OnStartAll, CanStartAll);
                }
                return startAllCommand;
            }
        }

        void OnStartAll()
        {
            if (DLThreadVM_1.State == DLState.EDL || DLThreadVM_1.State == DLState.HLOS)
            {
                DLThreadVM_1.StartDownloadCommand.Execute(null);
                //Thread.Sleep(500);
            }
            
            if (DLThreadVM_2.State == DLState.EDL || DLThreadVM_2.State == DLState.HLOS)
            {
                DLThreadVM_2.StartDownloadCommand.Execute(null);
                //Thread.Sleep(500);
            }
            
            if (DLThreadVM_3.State == DLState.EDL || DLThreadVM_3.State == DLState.HLOS)
            {
                DLThreadVM_3.StartDownloadCommand.Execute(null);
                //Thread.Sleep(500);
            }
            
            if (DLThreadVM_4.State == DLState.EDL || DLThreadVM_4.State == DLState.HLOS)
            {
                DLThreadVM_4.StartDownloadCommand.Execute(null);
                //Thread.Sleep(500);
            }
            
            if (DLThreadVM_5.State == DLState.EDL || DLThreadVM_5.State == DLState.HLOS)
            {
                DLThreadVM_5.StartDownloadCommand.Execute(null);
                //Thread.Sleep(500);
            }
            
            if (DLThreadVM_6.State == DLState.EDL || DLThreadVM_6.State == DLState.HLOS)
            {
                DLThreadVM_6.StartDownloadCommand.Execute(null);
                //Thread.Sleep(500);
            }
            
            if (DLThreadVM_7.State == DLState.EDL || DLThreadVM_7.State == DLState.HLOS)
            {
                DLThreadVM_7.StartDownloadCommand.Execute(null);
                //Thread.Sleep(500);
            }
            
            if (DLThreadVM_8.State == DLState.EDL || DLThreadVM_8.State == DLState.HLOS)
            {
                DLThreadVM_8.StartDownloadCommand.Execute(null);
                //Thread.Sleep(500);
            }
        }

        bool CanStartAll()
        {
            bool canStart = false;
            if (DLThreadVM_1.State == DLState.EDL || DLThreadVM_1.State == DLState.HLOS)
            {
                canStart = true;
            }
            if (DLThreadVM_2.State == DLState.EDL || DLThreadVM_2.State == DLState.HLOS)
            {
                canStart = true;
            }
            if (DLThreadVM_3.State == DLState.EDL || DLThreadVM_3.State == DLState.HLOS)
            {
                canStart = true;
            }
            if (DLThreadVM_4.State == DLState.EDL || DLThreadVM_4.State == DLState.HLOS)
            {
                canStart = true;
            }
            if (DLThreadVM_5.State == DLState.EDL || DLThreadVM_5.State == DLState.HLOS)
            {
                canStart = true;
            }
            if (DLThreadVM_6.State == DLState.EDL || DLThreadVM_6.State == DLState.HLOS)
            {
                canStart = true;
            }
            if (DLThreadVM_7.State == DLState.EDL || DLThreadVM_7.State == DLState.HLOS)
            {
                canStart = true;
            }
            if (DLThreadVM_8.State == DLState.EDL || DLThreadVM_8.State == DLState.HLOS)
            {
                canStart = true;
            }
            return canStart;
            //return false;
        }
        #endregion

        #region device changed handler
        private void Instance_DeviceRemoved(object sender, DeviceChangedEventArgs e)
        {
            switch (e.DLThread.ThreadID)
            {
                case 1:
                    DLThreadVM_1.UnloadThread();
                    break;
                case 2:
                    DLThreadVM_2.UnloadThread();
                    break;
                case 3:
                    DLThreadVM_3.UnloadThread();
                    break;
                case 4:
                    DLThreadVM_4.UnloadThread();
                    break;
                case 5:
                    DLThreadVM_5.UnloadThread();
                    break;
                case 6:
                    DLThreadVM_6.UnloadThread();
                    break;
                case 7:
                    DLThreadVM_7.UnloadThread();
                    break;
                case 8:
                    DLThreadVM_8.UnloadThread();
                    break;
            }
        }

        private void Instance_DeviceAdded(object sender, DeviceChangedEventArgs e)
        {
            switch (e.DLThread.ThreadID)
            {
                case 1:
                    DLThreadVM_1.LoadThread(e.DLThread);
                    break;
                case 2:
                    DLThreadVM_2.LoadThread(e.DLThread);
                    break;
                case 3:
                    DLThreadVM_3.LoadThread(e.DLThread);
                    break;
                case 4:
                    DLThreadVM_4.LoadThread(e.DLThread);
                    break;
                case 5:
                    DLThreadVM_5.LoadThread(e.DLThread);
                    break;
                case 6:
                    DLThreadVM_6.LoadThread(e.DLThread);
                    break;
                case 7:
                    DLThreadVM_7.LoadThread(e.DLThread);
                    break;
                case 8:
                    DLThreadVM_8.LoadThread(e.DLThread);
                    break;
            }
        }
        #endregion

        public void Close()
        {
            DLMgr.Instance.DeviceAdded -= Instance_DeviceAdded;
            DLMgr.Instance.DeviceRemoved -= Instance_DeviceRemoved;
            DLMgr.Instance.StopWatching();
        }
    }
}
