using Simulation.Engine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarDES.Models
{
    internal class Zcu: SimObj
        
    {
        private readonly OhtRailPoint[] _stopIds;
        private readonly OhtRailPoint[] _resetIds;

        public Zcu(uint id, string name = "") : base(id, name)
        {
        }
        public Zcu(uint id, OhtRailPoint[] stopIds, OhtRailPoint[] resetIds , string name = "") : base(id, name)
        {
            _stopIds = stopIds;
            _resetIds = resetIds;
        }

        public override string ToString() => $"ID : {base.ID}, Name : {base.Name} stopIds: {string.Join<OhtRailPoint>(", ", _stopIds)}, resetIds: ({string.Join<OhtRailPoint>(", ", _resetIds)})";
    }
}
