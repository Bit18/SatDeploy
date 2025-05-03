using SatDeploy.Data.Raw;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace SatDeploy.Data
{
    public class Library : IData
    {
        public int Id
        {
            get => Base.Id;
        }
        public string Name
        {
            get => Base.Name;
            set {
                if (Exists)
                {
                    try 
                    { 
                        DeployData c = DeployData.Instance;
                        Directory.Move(c.Configuration.SourceCodeLocation + "\\Libraries\\" + Base.Name, c.Configuration.SourceCodeLocation + "\\Libraries\\" + value);
                        Directory.Move(c.Configuration.BuildLocation + "\\Libraries\\" + Base.Name, c.Configuration.BuildLocation + "\\Libraries\\" + value);
                    }
                    catch (IOException e) {
                        MessageBox.Show(e.Message);
                        DeployData c = DeployData.Instance;
                        try { Directory.Move(c.Configuration.SourceCodeLocation + "\\Libraries\\" + value, c.Configuration.SourceCodeLocation + "\\Libraries\\" + Base.Name); }
                        catch { }
                        try { Directory.Move(c.Configuration.BuildLocation + "\\Libraries\\" + value, c.Configuration.BuildLocation + "\\Libraries\\" + Base.Name); }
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
        public List<string> Requirements
        {
            get => Base.Requirements;
            set { Base.Requirements = value; OnPropertyChanged(); }
        }

        public bool New { get; set; }
        public void UsedBy(Appl app)
        {
            New = false;
        }

        IRaw IData.Base => Base;
        internal D_Library_1 Base { get; private set; }
        public Library() : this(new D_Library_1()) { }
        public Library(bool newApplication = false) : this(new D_Library_1(), newApplication) { }
        internal Library(D_Library_1 b, bool newLibrary = false)
        {
            Base = b;

            New = newLibrary;
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
