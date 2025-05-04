using SatDeploy.Data.Raw;
using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Net;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace SatDeploy.Data
{
    public class Computer : IData
    {
        public string Id
        {
            get => Base.Id;
            set { Base.Id = value; OnPropertyChanged(); }
        }
        public string Description
        {
            get => Base.Description;
            set { Base.Description = value; OnPropertyChanged(); }
        }
        public int SourceAppId
        {
            get => Base.SourceAppId;
            private set { Base.SourceAppId = value; OnPropertyChanged(); }
        }
        private Appl? _sourceApp = null;
        public Appl? SourceApp
        {
            get => _sourceApp;
            set {
                if (_sourceApp == value) return;
                if (SourceApp != null) SourceApp.PropertyChanged -= SourceApp_PropertyChanged;
                _sourceApp = value;
                if (value != null)
                {
                    value.PropertyChanged += SourceApp_PropertyChanged;
                    value.SetAsSourceOf(this);
                    SourceAppId = value.Id;
                    if (!value.Exists && this.Selected) this.Selected = false;
                }
                else
                {
                    SourceAppId = -1;
                }
                OnPropertyChanged(); 
            }
        }

        private void SourceApp_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName != nameof(Appl.Exists)) return;
            Appl? s = sender as Appl;
            if (s != null && s.Exists == false && this.Selected) { this.Selected = false; }
        }

        private bool _exists;
        public bool Exists
        {
            get => _exists;
            set { _exists = value;
                if (!_exists && this.Selected) { this.Selected = false; }
                OnPropertyChanged(); }
        }

        public bool AllowFilter { get; set; } = false;
        public bool Selected
        {
            get => Base.Selected;
            set { 
                Base.Selected = value; 
                OnPropertyChanged();
                if (AllowFilter) DeployData.Instance.Configuration.ApplyComputerFilter();
            }
        }

        public string DeployedAppName
        {
            get => Base.DeployedAppName;
            set { Base.DeployedAppName = value; OnPropertyChanged(); }
        }
        public int DeployedAppIteration
        {
            get => Base.DeployedAppIteration;
            set { Base.DeployedAppIteration = value; OnPropertyChanged(); }
        }
        public string DeployedAppInfo
        {
            get => Base.DeployedAppInfo;
            set { Base.DeployedAppInfo = value; OnPropertyChanged(); }
        }

        IRaw IData.Base => Base;
        internal D_Computer_1 Base { get; private set; }


        public Computer() : this(new D_Computer_1()) { }
        internal Computer(D_Computer_1 b)
        {
            Base = b;
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
