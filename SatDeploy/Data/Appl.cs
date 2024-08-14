using SatDeploy.Data.Raw;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace SatDeploy.Data
{
    public class Appl : INotifyPropertyChanged, IData
    {
        public int Id { 
            get => Base.Id;
            //set { Base.Id = value; OnPropertyChanged(); }
        }
        public string Name
        {
            get => Base.Name;
            set { Base.Name = value; New = false; OnPropertyChanged(); }
        }

        private bool _exists;
        public bool Exists
        {
            get => _exists;
            set { _exists = value; OnPropertyChanged(); }
        }

        public bool New { get; set; }

        IRaw IData.Base => Base;
        internal D_Appl_1 Base { get; private set; }
        public Appl() : this(new D_Appl_1()) { }
        public Appl(bool newApplication = false) : this(new D_Appl_1(), newApplication) { }
        internal Appl(D_Appl_1 b, bool newApplication = false)
        {
            Base = b;
            Libraries = new(_librariesCollection);

            foreach (var db in Base.Libraries)
                _librariesCollection.Add(db);
            _librariesCollection.CollectionChanged += Libraries_CollectionChanged;

            New = newApplication;
        }

        public void addLibrary(string lib)
        {
            _librariesCollection.Add(lib);
            New = false;
        }
        public void removeLibrary(string lib)
        {
            _librariesCollection.Remove(lib);
            New = false;
        }

        public void SetAsSourceOf(Computer comp)
        {
            New = false;
        }

        private ObservableCollection<string> _librariesCollection { get; set; } = new();
        public ReadOnlyObservableCollection<string> Libraries { get; private set; }


        public event NotifyCollectionChangedEventHandler? LibrariesCollectionChanged
        {
            add { ((INotifyCollectionChanged)Libraries).CollectionChanged += value; }
            remove { ((INotifyCollectionChanged)Libraries).CollectionChanged -= value; }
        }
        private void Libraries_CollectionChanged(object? sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            switch (e.Action)
            {
                case NotifyCollectionChangedAction.Add:
                    {
                        if (e.NewItems is not null)
                            foreach (string added in e.NewItems) Base.Libraries.Add(added);
                        break;
                    }
                case NotifyCollectionChangedAction.Remove:
                    {
                        if (e.OldItems is not null)
                            foreach (string removed in e.OldItems) Base.Libraries.Remove(removed);
                        break;
                    }
            }

            OnPropertyChanged(nameof(_librariesCollection));
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
