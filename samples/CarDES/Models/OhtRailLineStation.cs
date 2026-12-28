using Simulation.Engine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarDES.Models
{
    public class OhtRailLineStation : SimObj
    {
        //<OhtRailLineStation _id="S009" _lineID="L0024" _distanceFromStart="1516" _type="0" Position="20000,33184,0"/>
        private readonly string _fullId;
        private readonly OhtRailLine _line;
        private readonly int _distanceFromStart;
        private readonly int _xPosition;
        private readonly int _yPosition;

        public OhtRailLineStation(uint id, string fullId, OhtRailLine line, int distanceFromStart, int xPosition, int yPostion, string name = "") : base(id, name)
        {
            _fullId = fullId;
            _line = line;
            _distanceFromStart = distanceFromStart;
            _xPosition = xPosition;
            _yPosition = yPostion;

        }
        public OhtRailLine GetLine() {
            return _line;
        }
        public string GetFullId() {
            return _fullId;
        }
        public int GetXPosition() {
            return _xPosition;
        }

        public int GetYPosition()
        {
            return _yPosition;
        }
        public int GetDistanceFromStart() {
            return _distanceFromStart;
        }

        public override string ToString() => $"ID : {base.ID},  FullID: {_fullId}, lineID : {_line.ToString()}, distanceFromStart: {_distanceFromStart},Pos: ({_xPosition}, {_yPosition})";
    }
}
