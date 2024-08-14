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
    public class Computer : INotifyPropertyChanged, IData
    {
        public string Id
        {
            get => Base.Id;
            set { Base.Id = value; OnPropertyChanged(); }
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
                _sourceApp = value;
                if (value != null)
                {
                    value.SetAsSourceOf(this);
                    SourceAppId = value.Id;
                }
                else
                {
                    SourceAppId = -1;
                }
                OnPropertyChanged(); 
            }
        }

        private bool _exists;
        public bool Exists
        {
            get => _exists;
            set { _exists = value; OnPropertyChanged(); }
        }

        IRaw IData.Base => Base;
        internal D_Computer_1 Base { get; private set; }


        public Computer() : this(new D_Computer_1()) { }
        internal Computer(D_Computer_1 b)
        {
            Base = b;
            //Libraries = new(_librariesCollection);

            //foreach (var db in Base.Libraries)
            //    _librariesCollection.Add(db);
            //_librariesCollection.CollectionChanged += Libraries_CollectionChanged;
        }

        //public void addLibrary(string lib)
        //{
        //    _librariesCollection.Add(lib);
        //}
        //public void removeLibrary(string lib)
        //{
        //    _librariesCollection.Remove(lib);
        //}

        //private ObservableCollection<string> _librariesCollection { get; set; } = new();
        //public ReadOnlyObservableCollection<string> Libraries { get; private set; }
        //public event NotifyCollectionChangedEventHandler? LibrariesCollectionChanged
        //{
        //    add { ((INotifyCollectionChanged)Libraries).CollectionChanged += value; }
        //    remove { ((INotifyCollectionChanged)Libraries).CollectionChanged -= value; }
        //}
        //private void Libraries_CollectionChanged(object? sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        //{
        //    switch (e.Action)
        //    {
        //        case NotifyCollectionChangedAction.Add:
        //            {
        //                if (e.NewItems is not null)
        //                    foreach (string added in e.NewItems) Base.Libraries.Add(added);
        //                break;
        //            }
        //        case NotifyCollectionChangedAction.Remove:
        //            {
        //                if (e.OldItems is not null)
        //                    foreach (string removed in e.OldItems) Base.Libraries.Remove(removed);
        //                break;
        //            }
        //    }

        //    OnPropertyChanged(nameof(_librariesCollection));
        //}

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
