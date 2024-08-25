using SatDeploy.Data.Raw;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace SatDeploy.Data
{
    public class Appl : IData
    {
        public int Id { 
            get => Base.Id;
            //set { Base.Id = value; OnPropertyChanged(); }
        }
        public string Name
        {
            get => Base.Name;
            set
            {
                if (Exists)
                {
                    try
                    {
                        DeployData c = DeployData.Instance;
                        Directory.Move(c.Configuration.SourceCodeLocation + "\\Applications\\" + Base.Name, c.Configuration.SourceCodeLocation + "\\Applications\\" + value);
                        Directory.Move(c.Configuration.BuildLocation + "\\Applications\\" + Base.Name, c.Configuration.BuildLocation + "\\Applications\\" + value);
                    }
                    catch (IOException e) {
                        MessageBox.Show(e.Message);
                        DeployData c = DeployData.Instance;
                        try { Directory.Move(c.Configuration.SourceCodeLocation + "\\Applications\\" + value, c.Configuration.SourceCodeLocation + "\\Applications\\" + Base.Name); }
                        catch { }
                        try { Directory.Move(c.Configuration.BuildLocation + "\\Applications\\" + value, c.Configuration.BuildLocation + "\\Applications\\" + Base.Name); }
                        catch { }
                        return;
                    }
                }
                Base.Name = value;
                New = false; 
                OnPropertyChanged(); 
            }
        }

        private bool _exists;
        public bool Exists
        {
            get => _exists;
            set { _exists = value; OnPropertyChanged(); }
        }
        public int Iteration
        {
            get => Base.Iteration;
            set { Base.Iteration = value; OnPropertyChanged(); }
        }
        public DateTime BuildDateTime
        {
            get => Base.BuildDateTime;
            set { Base.BuildDateTime = value; OnPropertyChanged(); }
        }
        public string InfoContents
        {
            get => Base.InfoContents;
            set { Base.InfoContents = value; OnPropertyChanged(); }
        }

        public bool New { get; set; }

        IRaw IData.Base => Base;
        internal D_Appl_1 Base { get; private set; }
        public Appl() : this(new D_Appl_1()) { }
        public Appl(bool newApplication = false) : this(new D_Appl_1(), newApplication) { }
        internal Appl(D_Appl_1 b, bool newApplication = false)
        {
            Base = b;
            //Libraries = new(_librariesCollection);
            ObservableCollection<Library> libraries = new ObservableCollection<Library>();

            //_libs = new(new ObservableCollection<string>());

            //foreach (var db in Base.Libraries)
            //{
            //    libraries.Add(new Library(db));
            //}
            _libraries = new ProtectedCollection<Library>(libraries, Libraries_CollectionChanged);


            //foreach (var db in Base.LibraryIds)
            //    _librariesCollection.Add(db);
            //_librariesCollection.CollectionChanged += Libraries_CollectionChanged;

            New = newApplication;
        }

        //public void Finalize()
        //{
        //    _libraries.
        //}

        public void addLibrary(Library lib)
        {
            _libraries.Add(lib);
            lib.UsedBy(this);
            New = false;
        }
        public void removeLibrary(Library lib)
        {
            _libraries.Remove(lib);
            New = false;
        }

        public void SetAsSourceOf(Computer comp)
        {
            New = false;
        }

        //private ObservableCollection<string> _librariesCollection { get; set; } = new();
        //public ReadOnlyObservableCollection<string> Libraries { get; private set; }
        private ProtectedCollection<Library> _libraries;
        public ReadOnlyObservableCollection<Library> Libraries { get => _libraries.Items; }

        private void Libraries_CollectionChanged(object? sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            switch (e.Action)
            {
                case NotifyCollectionChangedAction.Add:
                    {
                        if (e.NewItems is not null)
                            foreach (Library added in e.NewItems) if(!Base.LibraryIds.Contains(added.Id)) Base.LibraryIds.Add(added.Id);
                        break;
                    }
                case NotifyCollectionChangedAction.Remove:
                    {
                        if (e.OldItems is not null)
                            foreach (Library removed in e.OldItems) if (Base.LibraryIds.Contains(removed.Id)) Base.LibraryIds.Remove(removed.Id);
                        break;
                    }
            }

            //OnPropertyChanged(nameof(_librariesCollection));
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
