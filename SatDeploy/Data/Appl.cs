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
        public List<string> Requirements
        {
            get => Base.Requirements;
            set { Base.Requirements = value; OnPropertyChanged(); }
        }
        public List<string> BuildProblems
        {
            get => Base.BuildProblems;
            set { Base.BuildProblems = value; 
                OnPropertyChanged();
                OnPropertyChanged(nameof(Valid));
            }
        }
        public bool Valid
        {
            get { return Base.BuildProblems.Count == 0; }
        }

        public DirectoryInfo? SourceLocation
        {
            get
            {
                Configuration c = DeployData.Instance.Configuration;
                DirectoryInfo applSource = new DirectoryInfo(c.SourceCodeLocation + "\\Applications");
                DirectoryInfo? applSourceDir = applSource.GetDirectories().FirstOrDefault(x => x.Name == Name);

                return applSourceDir;
            }
        }

        public DirectoryInfo? TargetLocation
        {
            get
            {

                Configuration c = DeployData.Instance.Configuration;
                DirectoryInfo applTarget = new DirectoryInfo(c.BuildLocation + "\\Applications");
                DirectoryInfo? applTargetDir = applTarget.GetDirectories().FirstOrDefault(x => x.Name == Name);

                return applTargetDir;
            }
        }

        public FileInfo? RequirementFile
        {
            get
            {
                if (SourceLocation != null)
                {
                    FileInfo[] reqfiles = SourceLocation.GetFiles("requirements.txt");
                    if (reqfiles.Length > 0) return reqfiles[0];
                }
                return null;
            }
        }

        public bool New { get; set; }

        IRaw IData.Base => Base;
        internal D_Appl_1 Base { get; private set; }
        public Appl() : this(new D_Appl_1()) { }
        public Appl(bool newApplication = false) : this(new D_Appl_1(), newApplication) { }
        internal Appl(D_Appl_1 b, bool newApplication = false)
        {
            Base = b;

            New = newApplication;
        }

        public void SetAsSourceOf(Computer comp)
        {
            New = false;
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
