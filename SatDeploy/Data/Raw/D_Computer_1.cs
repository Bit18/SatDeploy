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
        public string Description { get; set; }
        public int SourceAppId { get; set; }
        public bool Selected { get; set; }
        public int Iteration {  get; set; }
        public string InfoContents { get; set; }

        [JsonConstructor]
        public D_Computer_1(string id, string description, int sourceAppId, bool selected, int iteration, string infoContents)
        {
            Id = id;
            Description = description;
            SourceAppId = sourceAppId;
            Selected = selected;
            Iteration = iteration;
            InfoContents = infoContents;
        }
        public D_Computer_1(string id) : this(id, "", -1, false, 0, "") { }
        internal D_Computer_1() : this("", "", -1, false, 0, "") { }
    }
}
