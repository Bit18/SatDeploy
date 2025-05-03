using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace SatDeploy.Data.Raw
{
    class D_Library_1 : IRaw
    {
        public int Id { get; }
        public string Name { get; set; }
        public int Iteration { get; set; }
        public DateTime BuildDateTime { get; set; }
        public string InfoContents { get; set; }
        public List<string> Requirements { get; set; }

        [JsonConstructor]
        public D_Library_1(int id, string name, int iteration, DateTime buildDateTime, string infoContents, List<string> requirements)
        {
            Id = id;
            Name = name;
            Iteration = iteration;
            BuildDateTime = buildDateTime;
            InfoContents = infoContents;
            Requirements = requirements;
        }
        public D_Library_1(int id, string name) : this(id, name, 0, DateTime.MinValue, "", new()) { }
        internal D_Library_1() : this(0, "") { }
    }
}
