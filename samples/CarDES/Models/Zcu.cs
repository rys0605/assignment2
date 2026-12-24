using Simulation.Engine;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarDES.Models
{
    public class Zcu: SimObj
        
    {
        //<ZCU _id="31" _name="ZCU-D31" _stopIDs="P0169" _resetIDs="P0171,P0176"/>
        private OhtRailPoint[] _stopIds;
        private OhtRailPoint[] _resetIds;

        public Zcu(uint id, OhtRailPoint[] stopIds, OhtRailPoint[] resetIds , string name = "") : base(id, name)
        {
            _stopIds = stopIds;
            _resetIds = resetIds;
        }
        public OhtRailPoint[] GetStopIds() {
            return _stopIds;
        }

        public OhtRailPoint[] GetResetIds()
        {
            return _resetIds;
        }
        public override string ToString() => $"ID : {base.ID}, Name : {base.Name} stopIds: {string.Join<OhtRailPoint>(", ", _stopIds)}, resetIds: ({string.Join<OhtRailPoint>(", ", _resetIds)})";
    }
}
