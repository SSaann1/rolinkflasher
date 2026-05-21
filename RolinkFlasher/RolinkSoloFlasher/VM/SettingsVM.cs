using MVVM.VMBase;
using QFILNET;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Windows;
using Microsoft.WindowsAPICodePack.Dialogs;

namespace RolinkSoloFlasher.VM
{
    public class SettingsVM : ViewModelBase
    {
        public SettingsVM()
        {
            cfg = Config.Load();
        }

        Config cfg;

        public string SWPath
        {
            get
            {
                return cfg.SWPath;
            }
            set
            {
                if (cfg.SWPath != value)
                {
                    cfg.SWPath = value;
                    NotifyPropertyChanged();
                }
            }
        }

        public DLMethod DLMethod
        {
            get
            {
                return cfg.DLMethod;
            }
            set
            {
                if (cfg.DLMethod != value)
                {
                    cfg.DLMethod = value;
                    NotifyPropertyChanged();
                }
            }
        }

        public bool IsSaveLog
        {
            get
            {
                return cfg.SaveLog;
            }
            set
            {
                if (cfg.SaveLog != value)
                {
                    cfg.SaveLog = value;
                    NotifyPropertyChanged();
                }
            }
        }

        public bool IsAutoStart
        {
            get
            {
                return cfg.IsAutoStart;
            }
            set
            {
                if (cfg.IsAutoStart != value)
                {
                    cfg.IsAutoStart = value;
                    NotifyPropertyChanged();
                }
            }
        }

        public bool IsResetAfterEDL
        {
            get
            {
                return cfg.IsResetAfterEDL;
            }
            set
            {
                if (cfg.IsResetAfterEDL != value)
                {
                    cfg.IsResetAfterEDL = value;
                    NotifyPropertyChanged();
                }
            }
        }

        RelayCommand setSWPathCommand;
        public ICommand SetSWPathCommand
        {
            get
            {
                return setSWPathCommand ?? (setSWPathCommand = new RelayCommand(OnSetSWPath));
            }
        }

        void OnSetSWPath()
        {
            var d = new CommonOpenFileDialog();
            d.IsFolderPicker = true;
            d.Title = "Select Image Path";
            d.RestoreDirectory = true;

            var res = d.ShowDialog();
            if (res == CommonFileDialogResult.Ok)
            {
                SWPath = d.FileName;
            }
        }

        RelayCommand clearPortBindingCommand;
        public ICommand ClearPortBindingCommand
        {
            get
            {
                return clearPortBindingCommand ?? (clearPortBindingCommand = new RelayCommand(OnClearPortBinding));
            }
        }

        void OnClearPortBinding()
        {
            cfg.PortMap.Clear();
            MessageBox.Show("Port Bindings cleared, Restart Application to take effect.");
        }

        RelayCommand confirmCommand;
        public ICommand ConfirmCommand
        {
            get
            {
                return confirmCommand ?? (confirmCommand = new RelayCommand(OnConfirm));
            }
        }

        void OnConfirm(object o)
        {
            cfg.Save();
            Window wnd = o as Window;
            wnd.Close();
        }

        RelayCommand cancelCommand;
        public ICommand CancelCommand
        {
            get
            {
                return cancelCommand ?? (cancelCommand = new RelayCommand(OnCancel));
            }
        }

        void OnCancel(object o)
        {
            Window wnd = o as Window;
            wnd.Close();
        }
    }
}
