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
    internal class ProtectedCollection<TData, TRaw> where TData : IData where TRaw : IRaw
    {
        private List<TRaw> _baseList;
        public ReadOnlyObservableCollection<TData> Items { get; private set; }

        public ProtectedCollection(ObservableCollection<TData> initCollection, List<TRaw> baseList) {
            _baseList = baseList;
            _itemCollection = initCollection;
            Items = new(_itemCollection);
            _itemCollection.CollectionChanged += Items_CollectionChanged;
        }

        public void Add(TData item)
        {
            if (!_itemCollection.Contains(item)) _itemCollection.Add(item);
        }
        public void Remove(TData item)
        {
            if (_itemCollection.Contains(item)) _itemCollection.Remove(item);
        }

        private ObservableCollection<TData> _itemCollection { get; set; } = new();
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
                            foreach (TData added in e.NewItems) _baseList.Add((TRaw)(added.Base));
                        break;
                    }
                case NotifyCollectionChangedAction.Remove:
                    {
                        if (e.OldItems is not null)
                            foreach (TData removed in e.OldItems) _baseList.Remove((TRaw)(removed.Base));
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
    internal class ProtectedCollection<TData> where TData : IData
    {
        //private List<TRaw> _baseList;
        public ReadOnlyObservableCollection<TData> Items { get; private set; }

        public ProtectedCollection(ObservableCollection<TData> initCollection, NotifyCollectionChangedEventHandler collectionChangedCallback)
        {
            //_baseList = baseList;
            _itemCollection = initCollection;
            Items = new(_itemCollection);
            _itemCollection.CollectionChanged += collectionChangedCallback;
        }

        public void Add(TData item)
        {
            if(!_itemCollection.Contains(item)) _itemCollection.Add(item);
        }
        public void Remove(TData item)
        {
            if (_itemCollection.Contains(item)) _itemCollection.Remove(item);
        }

        private ObservableCollection<TData> _itemCollection { get; set; } = new();
        public event NotifyCollectionChangedEventHandler? ItemsCollectionChanged
        {
            add { ((INotifyCollectionChanged)Items).CollectionChanged += value; }
            remove { ((INotifyCollectionChanged)Items).CollectionChanged -= value; }
        }
        //private void Items_CollectionChanged(object? sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        //{
        //    switch (e.Action)
        //    {
        //        case NotifyCollectionChangedAction.Add:
        //            {
        //                if (e.NewItems is not null)
        //                    foreach (TData added in e.NewItems) _baseList.Add((TRaw)(added.Base));
        //                break;
        //            }
        //        case NotifyCollectionChangedAction.Remove:
        //            {
        //                if (e.OldItems is not null)
        //                    foreach (TData removed in e.OldItems) _baseList.Remove((TRaw)(removed.Base));
        //                break;
        //            }
        //    }

        //    OnPropertyChanged(nameof(_itemCollection));
        //}

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
