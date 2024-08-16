using SatDeploy.Data.Raw;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SatDeploy.Data
{
    internal interface IData : INotifyPropertyChanged
    {
        internal IRaw Base { get; }
    }
}
