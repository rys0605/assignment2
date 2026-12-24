
using Simulation.Engine;
using System.Xml.Linq;

namespace CarDES.Models
{
    public class OhtRailPoint : SimObj
    {
        //<OhtRailPoint _id="P0001" Position="5700,20000,0" _type="0" _ZcuList_ID="ZCU-D01"/>

        private readonly string _fullId;
        private readonly int _xPosition;
        private readonly int _yPosition;
        private readonly string _ZcuListId;

        public OhtRailPoint(uint id, string fullId, int xPosition, int yPosition, string zcuListId, string name = "") : base(id, name)
        {
            _fullId = fullId;
            _xPosition = xPosition;
            _yPosition = yPosition;
            _ZcuListId = zcuListId;
        }

        public string GetFullId() {
            return _fullId;
        }
        public int GetXPosition() {
            return _xPosition;
        }
        public int GetYPosition() {
            return _yPosition;
        }
        public override string ToString() => $"ID : {base.ID},  FullID: {_fullId}, Pos: ({_xPosition}, {_yPosition},  zcuList : {_ZcuListId})";
    }
}
