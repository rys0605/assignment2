using Simulation.Engine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarDES.Models
{
    internal class OhtRailLineStation : SimObj
    {

        private readonly string _fullId;
        private readonly OhtRailLine _lineId;
        private readonly int _distanceFromStart;
        private readonly int _xPosition;
        private readonly int _yPosition;

        public OhtRailLineStation(uint id, string name = "") : base(id, name)
        {
        }
        public OhtRailLineStation(uint id, string fullId, OhtRailLine lineId, int distanceFromStart, int xPosition, int yPostion, string name = "") : base(id, name)
        {
            _fullId = fullId;
            _lineId = lineId;
            _distanceFromStart = distanceFromStart;
            _xPosition = xPosition;
            _yPosition = yPostion;

        }
        public override string ToString() => $"ID : {base.ID},  FullID: {_fullId}, lineID : {_lineId.ToString()}, distanceFromStart: {_distanceFromStart},Pos: ({_xPosition}, {_yPosition})";
    }
}
