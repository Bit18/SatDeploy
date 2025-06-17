using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace SatDeploy.Data.Raw
{
    class D_Appl_1 : IRaw
    {
        public int Id { get; }
        public string Name { get; set; }
        //public List<int> LibraryIds { get; set; }
        public int Iteration { get; set; }
        public DateTime BuildDateTime { get; set; }
        public string InfoContents { get; set; }
        public List<string> Requirements { get; set; }
        public List<string> BuildProblems { get; set; }

        [JsonConstructor]
        public D_Appl_1(int id, string name, int iteration, DateTime buildDateTime, string infoContents, List<string> requirements, List<string> buildProblems)
        {
            Id = id;
            Name = name;
            //LibraryIds = libraryIds;
            Iteration = iteration;
            BuildDateTime = buildDateTime;
            InfoContents = infoContents;
            Requirements = requirements;
            BuildProblems = buildProblems;
        }
        public D_Appl_1(int id, string name) : this(id, name, 0, DateTime.MinValue, "", new(), new()) { }
        internal D_Appl_1() : this(0, "") { }
    }
}
