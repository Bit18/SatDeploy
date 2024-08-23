using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace SatDeploy.Data.Raw
{
    class D_Configuration_1 : IRaw
    {
        public int LibraryIdCounter { get; set; }
        public int AppIdCounter { get; set; }
        public List<D_Computer_1> Computers { get; set; }
        public List<D_Appl_1> Applications { get; set; }
        public List<D_Library_1> Libraries { get; set; }
        public string BuildLocation { get; set; }
        public string SourceCodeLocation { get; set; }
        public string ComputersLocation { get; set; }

        [JsonConstructor]
        public D_Configuration_1(int libraryIdCounter, int appIdCounter, List<D_Computer_1> computers, List<D_Appl_1> applications, List<D_Library_1> libraries, string buildLocation, string sourceCodeLocation, string computersLocation)
        {
            LibraryIdCounter = libraryIdCounter;
            AppIdCounter = appIdCounter;
            Computers = computers;
            Applications = applications;
            Libraries = libraries;
            BuildLocation = buildLocation;
            SourceCodeLocation = sourceCodeLocation;
            ComputersLocation = computersLocation;
        }
        internal D_Configuration_1() : this(0, 0, new(), new(), new(), "", "", "") { }
    }
}
