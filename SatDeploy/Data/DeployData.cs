using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.Eventing.Reader;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Threading;
using System.Xml.Linq;
using SatDeploy.Build;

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

        public void BuildAndDeploy(List<Computer> deployList)
        {
            Configuration.Refresh();
            Builder.Build(Configuration);

            foreach (Computer c in deployList)
            {
                if (c.Exists && Configuration.Computers.Count(x => x.Id == c.Id) > 0)
                {
                    var compLoc = Configuration.ComputersLocation + "\\" + c.Id;
                    var compDir = new DirectoryInfo(compLoc);

                    foreach (FileInfo file in compDir.GetFiles()) file.Delete();
                    foreach (DirectoryInfo dir in compDir.GetDirectories())
                        if (dir.Name != "config")
                            dir.Delete(true);

                    Appl? app = Configuration.Applications.FirstOrDefault(x => x.Id == c.SourceAppId);

                    if (app != null && app.Exists)
                    {
                        var buildDir = new DirectoryInfo(Configuration.BuildLocation + "\\Applications\\" + app.Name);

                        Builder.CopyDirectory(buildDir, compDir, true);

                        //compDir.CreateSubdirectory("!_" + app.Name);

                        c.DeployedAppName = app.Name;
                        c.DeployedAppIteration = app.Iteration;
                        c.DeployedAppInfo = app.InfoContents;
                    }
                    else
                    {
                        c.DeployedAppName = "";
                        c.DeployedAppIteration = 0;
                        c.DeployedAppInfo = "";
                    }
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
