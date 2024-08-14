using SatDeploy.Data.Raw;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace SatDeploy.Data
{
    class Configuration : INotifyPropertyChanged
    {
        private int AppIdCounter
        {
            get => Base.AppIdCounter;
            set
            {
                Base.AppIdCounter = value;
                OnPropertyChanged();
            }
        }
        public string SourceCodeLocation
        {
            get => Base.SourceCodeLocation;
            set { Base.SourceCodeLocation = value;
                UpdateApplicationList();
                OnPropertyChanged(); }
        }
        public string ComputersLocation
        {
            get => Base.ComputersLocation;
            set { Base.ComputersLocation = value; 
                UpdateComputersList();
                OnPropertyChanged(); }
        }



        internal D_Configuration_1 Base { get; private set; }
        public Configuration() : this(new D_Configuration_1()) { }
        internal Configuration(D_Configuration_1 b)
        {
            Base = b;
            Computers = new(_computersCollection);
            Applications = new(_applicationCollection);
            _libs = new(new ObservableCollection<string>());

            foreach (var db in Base.Applications)
                _applicationCollection.Add(new Appl(db));
            _applicationCollection.CollectionChanged += Application_CollectionChanged;

            foreach (var db in Base.Computers)
            {
                Computer comp = new Computer(db);
                Appl? app = Applications.FirstOrDefault(x => x.Id == comp.SourceAppId);
                //foreach (var app in Base.Applications) if (app != null && app.)
                comp.SourceApp = app;
                _computersCollection.Add(comp);
            }
            _computersCollection.CollectionChanged += Computers_CollectionChanged;

            Refresh();
        }

        public void Refresh()
        {
            UpdateComputersList();
            UpdateApplicationList();
            UpdateLibrariesList();
        }

        #region Applications
        private void UpdateApplicationList()
        {
            if (Directory.Exists(SourceCodeLocation))
            {
                DirectoryInfo sourceDir = new DirectoryInfo(SourceCodeLocation+"\\Applications");
                foreach (DirectoryInfo d in sourceDir.GetDirectories())
                {
                    if (Applications.Count(x => x.Name == d.Name) == 0)
                    {
                        int appId = Base.AppIdCounter++;
                        addApplication(new Appl(new D_Appl_1(appId, d.Name, new()), true));
                    }
                }
                List<Appl> rem = new List<Appl>();
                foreach (Appl app in Applications)
                {
                    if (app.Exists == true && sourceDir.GetDirectories().Count(x => x.Name == app.Name) == 0)
                    {
                        if (app.New) rem.Add(app);
                        app.Exists = false;
                    }
                    else if (app.Exists == false && sourceDir.GetDirectories().Count(x => x.Name == app.Name) > 0)
                    {
                        app.Exists = true;
                    }
                }
                foreach (Appl app in rem)
                {
                    removeApplication(app);
                }
            }
        }

        public void addApplication(Appl app)
        {
            _applicationCollection.Add(app);
        }
        public void removeApplication(Appl app)
        {
            _applicationCollection.Remove(app);
        }

        private ObservableCollection<Appl> _applicationCollection { get; set; } = new();
        public ReadOnlyObservableCollection<Appl> Applications { get; private set; }
        public event NotifyCollectionChangedEventHandler? ApplicationCollectionChanged
        {
            add { ((INotifyCollectionChanged)Applications).CollectionChanged += value; }
            remove { ((INotifyCollectionChanged)Applications).CollectionChanged -= value; }
        }
        private void Application_CollectionChanged(object? sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            switch (e.Action)
            {
                case NotifyCollectionChangedAction.Add:
                    {
                        if (e.NewItems is not null)
                            foreach (Appl added in e.NewItems) Base.Applications.Add(added.Base);
                        break;
                    }
                case NotifyCollectionChangedAction.Remove:
                    {
                        if (e.OldItems is not null)
                            foreach (Appl removed in e.OldItems) Base.Applications.Remove(removed.Base);
                        break;
                    }
            }

            OnPropertyChanged(nameof(_applicationCollection));
        }
        #endregion

        #region Computers
        private void UpdateComputersList()
        {
            if (Directory.Exists(ComputersLocation)) { 
                DirectoryInfo compDir = new DirectoryInfo(ComputersLocation);
                foreach (DirectoryInfo d in compDir.GetDirectories())
                {
                    if (Computers.Count(x => x.Id == d.Name) == 0)
                    {
                        addComputer(new Computer(new D_Computer_1(d.Name, -1)));
                    }
                }
                foreach(Computer comp in Computers)
                {
                    if (comp.SourceAppId > -1 && Applications.Count(x => x.Id == comp.SourceAppId) == 0) { comp.SourceApp = null; }
                    if (compDir.GetDirectories().Count(x => x.Name == comp.Id) == 0) 
                        comp.Exists = false;
                    else 
                        comp.Exists = true;
                }
            }
        }

        public void addComputer(Computer comp)
        {
            _computersCollection.Add(comp);
        }
        public void removeComputer(Computer comp)
        {
            _computersCollection.Remove(comp);
        }

        private ObservableCollection<Computer> _computersCollection { get; set; } = new();
        public ReadOnlyObservableCollection<Computer> Computers { get; private set; }
        public event NotifyCollectionChangedEventHandler? ComputersCollectionChanged
        {
            add { ((INotifyCollectionChanged)Computers).CollectionChanged += value; }
            remove { ((INotifyCollectionChanged)Computers).CollectionChanged -= value; }
        }
        private void Computers_CollectionChanged(object? sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            switch (e.Action)
            {
                case NotifyCollectionChangedAction.Add:
                    {
                        if (e.NewItems is not null)
                            foreach (Computer added in e.NewItems) Base.Computers.Add(added.Base);
                        break;
                    }
                case NotifyCollectionChangedAction.Remove:
                    {
                        if (e.OldItems is not null)
                            foreach (Computer removed in e.OldItems) Base.Computers.Remove(removed.Base);
                        break;
                    }
            }

            OnPropertyChanged(nameof(_computersCollection));
        }
        #endregion

        #region Libraries

        private void UpdateLibrariesList()
        {
            ObservableCollection<string> libs = new ObservableCollection<string>();
            if (Directory.Exists(SourceCodeLocation))
            {
                DirectoryInfo sourceDir = new DirectoryInfo(SourceCodeLocation + "\\Libraries");
                foreach (DirectoryInfo d in sourceDir.GetDirectories())
                {
                    libs.Add(d.Name);
                }
            }
            _libs = new(libs);

            foreach (Appl app in Applications)
            {
                List<string> rem = new();

                foreach (string lib in app.Libraries)
                    if (Libraries.Count(x => x == lib) == 0) { rem.Add(lib); }

                foreach (string lib in rem)
                    app.removeLibrary(lib);
            }
        }

        private ReadOnlyObservableCollection<string> _libs;
        public ReadOnlyObservableCollection<string> Libraries { get => _libs; }

        #endregion

        public void Save(string fileName)
        {
            Refresh();

            var options = new JsonSerializerOptions { WriteIndented = true };
            string jsonString = JsonSerializer.Serialize<D_Configuration_1>(Base, options);
            Debug.WriteLine("JSON: " + jsonString);

            File.WriteAllText(fileName, jsonString);
        }
        public static Configuration Load(string fileName)
        {
            if (File.Exists(fileName) == false) return new Configuration();

            string jsonStr = File.ReadAllText(fileName);
            D_Configuration_1? RawData = JsonSerializer.Deserialize<D_Configuration_1>(jsonStr);

            if (RawData != null)
                return new Configuration(RawData);
            else
                throw new Exception("Config.json could not be loaded!");
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
