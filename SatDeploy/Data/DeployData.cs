using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Threading;
using System.Xml.Linq;

namespace SatDeploy.Data
{
    public sealed class DeployData : INotifyPropertyChanged
    {
        private string _configFile = "config.json";
        public Configuration Configuration { get; }
        private Appl? _selectedApplication = null;
        public Appl? SelectedApplication
        {  
            get => _selectedApplication;
            set
            {
                _selectedApplication = value;
                OnPropertyChanged();
            }
        }

        private DispatcherTimer t;

        private static readonly Lazy<DeployData> lazy =
            new Lazy<DeployData>(() => new DeployData());
        public static DeployData Instance { get { return lazy.Value; } }
        private DeployData() {
            Configuration = Configuration.Load(_configFile);

            t = new DispatcherTimer(DispatcherPriority.SystemIdle); 
            t.Tick += new EventHandler(OnTimedEvent);
            t.Interval = TimeSpan.FromMilliseconds(3000);
            t.Start();
        }

        public void Deploy(List<Computer> deployList)
        {
            Configuration.Refresh();

            foreach (Computer c in deployList)
            {
                if (c.Exists && Configuration.Computers.Count(x => x.Id == c.Id) > 0)
                {
                    var compLoc = Configuration.ComputersLocation + "\\" + c.Id;
                    var compDir = new DirectoryInfo(compLoc);

                    foreach (FileInfo file in compDir.GetFiles())
                    {
                        file.Delete();
                    }
                    foreach (DirectoryInfo dir in compDir.GetDirectories())
                    {
                        dir.Delete(true);
                    }

                    Appl? app = Configuration.Applications.FirstOrDefault(x => x.Id == c.SourceAppId);

                    if (app != null && app.Exists)
                    {
                        compDir.CreateSubdirectory("!_" + app.Name);

                        var sourceLoc = new DirectoryInfo(Configuration.SourceCodeLocation + "\\Applications\\" + app.Name);

                        foreach (Library lib in app.Libraries)
                        {
                            if (lib.Exists)
                            {
                                var libDir = new DirectoryInfo(Configuration.SourceCodeLocation + "\\Libraries\\" + lib.Name);
                                CopyDirectory(libDir.FullName, compDir.FullName + "\\" + lib, true);
                            }
                        }

                        foreach (DirectoryInfo dir in sourceLoc.GetDirectories())
                        {
                            CopyDirectory(dir.FullName, compLoc + "\\" + dir.Name, true);
                        }
                        foreach (FileInfo f in sourceLoc.GetFiles())
                        {
                            if (f.Extension == ".lua")
                            {
                                f.CopyTo(Path.Combine(compDir.FullName, f.Name));
                            }
                        }
                    }
                }
            }
        }
        private void CopyDirectory(string sourceDir, string destinationDir, bool recursive)
        {
            var dir = new DirectoryInfo(sourceDir);

            if (!dir.Exists)
                throw new DirectoryNotFoundException($"Source directory not found: {dir.FullName}");

            DirectoryInfo[] dirs = dir.GetDirectories();
            Directory.CreateDirectory(destinationDir);

            foreach (FileInfo file in dir.GetFiles())
            {
                string targetFilePath = Path.Combine(destinationDir, file.Name);
                file.CopyTo(targetFilePath);
            }
            if (recursive)
            {
                foreach (DirectoryInfo subDir in dirs)
                {
                    string newDestinationDir = Path.Combine(destinationDir, subDir.Name);
                    CopyDirectory(subDir.FullName, newDestinationDir, true);
                }
            }
        }

        public void Save()
        {
            Configuration.Save(_configFile);
        }

        private void OnTimedEvent(Object? sender, EventArgs e)
        {
            Save();
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
