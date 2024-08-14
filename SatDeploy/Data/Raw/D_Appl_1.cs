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
        public List<string> Libraries { get; set; }

        [JsonConstructor]
        public D_Appl_1(int id, string name, List<string> libraries)
        {
            Id = id;
            Name = name;
            Libraries = libraries;
        }
        internal D_Appl_1() : this(0, "", new()) { }
    }
}
