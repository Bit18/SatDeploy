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
using System.Runtime.InteropServices;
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
                UpdateLibrariesList();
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
            ObservableCollection<Computer> computers = new ObservableCollection<Computer>();
            ObservableCollection<Appl> applications = new ObservableCollection<Appl>();
            //ObservableCollection<Library> libraries = new ObservableCollection<Library>();

            _libs = new(new ObservableCollection<string>());

            //foreach (var db in Base.Libraries)
            //{
            //    libraries.Add(new Library(db));
            //}
            //_libraries = new ProtectedCollection<Library, D_Library_1>(applications, Base.Applications);

            foreach (var db in Base.Applications)
            {
                applications.Add(new Appl(db));
            }
            _applications = new ProtectedCollection<Appl, D_Appl_1>(applications, Base.Applications);

            foreach (var db in Base.Computers)
            {
                Computer comp = new Computer(db);
                Appl? app = Applications.FirstOrDefault(x => x.Id == comp.SourceAppId);
                comp.SourceApp = app;
                computers.Add(comp);
            }
            _computers = new ProtectedCollection<Computer, D_Computer_1>(computers, Base.Computers);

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
                        _applications.Add(new Appl(new D_Appl_1(appId, d.Name, new()), true));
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
                    _applications.Remove(app);
                }
            }
        }
        private ProtectedCollection<Appl, D_Appl_1> _applications;
        public ReadOnlyObservableCollection<Appl> Applications { get => _applications.Items; }

        public void removeApplication(Appl app)
        {
            _applications.Remove(app);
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
                        _computers.Add(new Computer(new D_Computer_1(d.Name, -1)));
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
        private ProtectedCollection<Computer, D_Computer_1> _computers;

        public ReadOnlyObservableCollection<Computer> Computers { get => _computers.Items; }

        public void removeComputer(Computer comp)
        {
            _computers.Remove(comp);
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
            OnPropertyChanged(nameof(Libraries));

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
