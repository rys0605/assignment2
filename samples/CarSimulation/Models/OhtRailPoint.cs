using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarSimulation.Models
{
    internal struct OhtRailPoint
    {
        //<OhtRailPoint _id="P0001" Position="5700,20000,0" _type="0" _ZcuList_ID="ZCU-D01"/>
        public string Id { get; }
        public int XPosition { get; }
        public int YPosition { get; }
        public string ZcuListId { get; }

        public OhtRailPoint(string id, int xPosition, int yPosition, string zcuListId) {
            Id = id;
            XPosition = xPosition;
            YPosition = yPosition;
            ZcuListId = zcuListId;
        }
    }
}
