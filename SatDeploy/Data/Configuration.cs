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
using System.Windows;
using System.Windows.Data;
using static System.Net.Mime.MediaTypeNames;

namespace SatDeploy.Data
{
    public class Configuration : INotifyPropertyChanged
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
        private int LibraryIdCounter
        {
            get => Base.LibraryIdCounter;
            set
            {
                Base.LibraryIdCounter = value;
                OnPropertyChanged();
            }
        }
        public string BuildLocation
        {
            get => Base.BuildLocation;
            set
            {
                Base.BuildLocation = value;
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
            ObservableCollection<Library> libraries = new ObservableCollection<Library>();

            //_libs = new(new ObservableCollection<string>());

            foreach (var db in Base.Libraries)
            {
                libraries.Add(new Library(db));
            }
            _libraries = new ProtectedCollection<Library, D_Library_1>(libraries, Base.Libraries);

            foreach (var db in Base.Applications)
            {
                Appl appl = new Appl(db);
                //foreach(int lib in db.LibraryIds)
                //{
                //    Library l = libraries.FirstOrDefault(x => x.Id == lib);
                //    if (l != null) appl.addLibrary(l);
                //}
                applications.Add(appl);
            }
            _applications = new ProtectedCollection<Appl, D_Appl_1>(applications, Base.Applications);

            foreach (var db in Base.Computers)
            {
                Computer comp = new Computer(db);
                bool sel = comp.Selected;
                Appl? app = Applications.FirstOrDefault(x => x.Id == comp.SourceAppId);
                comp.SourceApp = app;
                computers.Add(comp);
                comp.Selected = sel;
                comp.AllowFilter = true;
            }
            _computers = new ProtectedCollection<Computer, D_Computer_1>(computers, Base.Computers);
            computerView = CollectionViewSource.GetDefaultView(_computers.Items);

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
            if (Directory.Exists(SourceCodeLocation + "\\Applications"))
            {
                DirectoryInfo sourceDir = new DirectoryInfo(SourceCodeLocation + "\\Applications");
                foreach (DirectoryInfo d in sourceDir.GetDirectories())
                {
                    if (Applications.Count(x => x.Name == d.Name) == 0)
                    {
                        int appId = Base.AppIdCounter++;
                        _applications.Add(new Appl(new D_Appl_1(appId, d.Name), true));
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
            else { 
                //throw new Exception(SourceCodeLocation + "\\Applications directory not found!"); 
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
                    if (d.Name == "Icons" || d.Name == "Sounds") { }
                    else if (Computers.Count(x => x.Id == d.Name) == 0)
                    {
                        _computers.Add(new Computer(new D_Computer_1(d.Name)));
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
            else { 
                //throw new Exception(ComputersLocation + " directory not found!");
            }
        }
        private ProtectedCollection<Computer, D_Computer_1> _computers;

        public ReadOnlyObservableCollection<Computer> Computers { get => _computers.Items; }

        private ICollectionView computerView;

        public ICollectionView ComputerView
        {
            get => computerView;
        }

        private string descriptionFilter = "";
        public string DescriptionFilter
        {
            get { return descriptionFilter; }
            set
            {
                if (descriptionFilter != value)
                {
                    descriptionFilter = value;
                    ApplyComputerFilter();
                    OnPropertyChanged();
                }
            }
        }
        private Appl applicationFilter = null;
        public Appl ApplicationFilter
        {
            get { return applicationFilter; }
            set
            {
                if (applicationFilter != value)
                {
                    applicationFilter = value;
                    ApplyComputerFilter();
                    OnPropertyChanged();
                }
            }
        }
        public void ApplyComputerFilter()
        {
            computerView.Filter = (object p) => {
                bool descriptionFiltered = (p as Computer).Description.Contains(descriptionFilter, StringComparison.OrdinalIgnoreCase);
                bool applicationFiltered = applicationFilter == null ? true : (p as Computer).SourceApp == applicationFilter;
                bool checkedComps = (p as Computer).Selected;
                return ((descriptionFiltered && applicationFiltered) || checkedComps);
            };
        }

        public void removeComputer(Computer comp)
        {
            _computers.Remove(comp);
        }
        #endregion

        #region Libraries

        private void UpdateLibrariesList()
        {
            if (Directory.Exists(SourceCodeLocation + "\\Libraries"))
            {
                DirectoryInfo sourceDir = new DirectoryInfo(SourceCodeLocation + "\\Libraries");
                foreach (DirectoryInfo d in sourceDir.GetDirectories())
                {
                    if (Libraries.Count(x => x.Name == d.Name) == 0)
                    {
                        int libId = Base.LibraryIdCounter++;
                        _libraries.Add(new Library(new D_Library_1(libId, d.Name), true));
                    }
                }
                List<Library> rem = new List<Library>();
                foreach (Library lib in Libraries)
                {
                    if (lib.Exists == true && sourceDir.GetDirectories().Count(x => x.Name == lib.Name) == 0)
                    {
                        if (lib.New) rem.Add(lib);
                        lib.Exists = false;
                    }
                    else if (lib.Exists == false && sourceDir.GetDirectories().Count(x => x.Name == lib.Name) > 0)
                    {
                        lib.Exists = true;
                    }
                }
                foreach (Library lib in rem)
                {
                    _libraries.Remove(lib);
                }
            }
            else { 
                //throw new Exception(SourceCodeLocation + "\\Libraries directory not found!"); 
            }


            //foreach (Appl app in Applications)
            //{
            //    List<string> rem = new();

            //    foreach (string lib in app.Libraries)
            //        if (Libraries.Count(x => x.Name == lib) == 0) { rem.Add(lib); }

            //    foreach (string lib in rem)
            //        app.removeLibrary(lib);
            //}
        }

        private ProtectedCollection<Library, D_Library_1> _libraries;

        public ReadOnlyObservableCollection<Library> Libraries { get => _libraries.Items; }

        public void removeLibrary(Library lib)
        {
            _libraries.Remove(lib);
            //foreach (Appl app in Applications)
            //{
            //    app.removeLibrary(lib);
            //}
        }

        public bool LibraryRenamed(Library l, string oldName)
        {
            foreach (Library lib in _libraries.Items)
            {
                FileInfo? reqFile = lib.RequirementFile;
                if (reqFile != null)
                {
                    string text = File.ReadAllText(reqFile.FullName);
                    text = text.Replace(oldName, l.Name);
                    File.WriteAllText(reqFile.FullName, text);
                }
            }
            foreach (Appl app in _applications.Items)
            {
                FileInfo? reqFile = app.RequirementFile;
                if (reqFile != null)
                {
                    string text = File.ReadAllText(reqFile.FullName);
                    text = text.Replace(oldName, l.Name);
                    File.WriteAllText(reqFile.FullName, text);
                }
            }
            return true;
        }
        #endregion

        public void Save(string fileName)
        {
            Refresh();

            var options = new JsonSerializerOptions { WriteIndented = true };
            string jsonString = JsonSerializer.Serialize<D_Configuration_1>(Base, options);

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
