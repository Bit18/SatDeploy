using SatDeploy.Data.Raw;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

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
                    DeployData c = DeployData.Instance;
                    Directory.Move(c.Configuration.SourceCodeLocation + "\\Libraries\\" + Base.Name, c.Configuration.SourceCodeLocation + "\\Libraries\\" + value);
                } 
                Base.Name = value;
                New = false; 
                OnPropertyChanged(); }
        }

        private bool _exists;
        public bool Exists
        {
            get => _exists;
            set { _exists = value; OnPropertyChanged(); }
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
