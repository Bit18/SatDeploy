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
        public int AppIdCounter { get; set; }
        public List<D_Computer_1> Computers { get; set; }
        public List<D_Appl_1> Applications { get; set; }
        public string SourceCodeLocation { get; set; }
        public string ComputersLocation { get; set; }

        [JsonConstructor]
        public D_Configuration_1(int appIdCounter, List<D_Computer_1> computers, List<D_Appl_1> applications, string sourceCodeLocation, string computersLocation)
        {
            AppIdCounter = appIdCounter;
            Computers = computers;
            Applications = applications;
            SourceCodeLocation = sourceCodeLocation;
            ComputersLocation = computersLocation;
        }
        internal D_Configuration_1() : this(0, new(), new(), "", "") { }
    }
}
