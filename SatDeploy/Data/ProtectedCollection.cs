using SatDeploy.Data.Raw;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace SatDeploy.Data
{
    internal class ProtectedCollection<TOne, TTwo> where TOne : IData where TTwo : IRaw
    {
        private List<TTwo> _baseList;
        public ReadOnlyObservableCollection<TOne> Items { get; private set; }

        public ProtectedCollection(ObservableCollection<TOne> initCollection, List<TTwo> baseList) {
            _baseList = baseList;
            _itemCollection = initCollection;
            Items = new(_itemCollection);
            _itemCollection.CollectionChanged += Items_CollectionChanged;
        }

        public void Add(TOne item)
        {
            _itemCollection.Add(item);
        }
        public void Remove(TOne item)
        {
            _itemCollection.Remove(item);
        }

        private ObservableCollection<TOne> _itemCollection { get; set; } = new();
        public event NotifyCollectionChangedEventHandler? ItemsCollectionChanged
        {
            add { ((INotifyCollectionChanged)Items).CollectionChanged += value; }
            remove { ((INotifyCollectionChanged)Items).CollectionChanged -= value; }
        }
        private void Items_CollectionChanged(object? sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            switch (e.Action)
            {
                case NotifyCollectionChangedAction.Add:
                    {
                        if (e.NewItems is not null)
                            foreach (TOne added in e.NewItems) _baseList.Add((TTwo)(added.Base));
                        break;
                    }
                case NotifyCollectionChangedAction.Remove:
                    {
                        if (e.OldItems is not null)
                            foreach (TOne removed in e.OldItems) _baseList.Remove((TTwo)(removed.Base));
                        break;
                    }
            }

            OnPropertyChanged(nameof(_itemCollection));
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
