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

        public string DeployedAppName {  get; set; }
        public int DeployedAppIteration {  get; set; }
        public string DeployedAppInfo { get; set; }

        [JsonConstructor]
        public D_Computer_1(string id, string description, int sourceAppId, bool selected,string deployedAppName, int deployedAppIteration, string deployedAppInfo)
        {
            Id = id;
            Description = description;
            SourceAppId = sourceAppId;
            Selected = selected;
            DeployedAppName = deployedAppName;
            DeployedAppIteration = deployedAppIteration;
            DeployedAppInfo = deployedAppInfo;
        }
        public D_Computer_1(string id) : this(id, "", -1, false, "",  0, "") { }
        internal D_Computer_1() : this("") { }
    }
}
