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

        [JsonConstructor]
        public D_Library_1(int id, string name)
        {
            Id = id;
            Name = name;
        }
        internal D_Library_1() : this(0, "") { }
    }
}
