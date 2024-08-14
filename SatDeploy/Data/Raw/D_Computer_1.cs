using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace SatDeploy.Data.Raw
{
    class D_Computer_1 : IRaw
    {        
        public string Id { get; set; }
        public int SourceAppId { get; set; }
        //public List<string> Libraries { get; set; }

        [JsonConstructor]
        public D_Computer_1(string id, int sourceAppId)
        {
            Id = id;
            SourceAppId = sourceAppId;
            //Libraries = libraries;
        }
        internal D_Computer_1() : this("", -1) { }
    }
}
