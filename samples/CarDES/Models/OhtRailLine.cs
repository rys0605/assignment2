using Simulation.Engine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarDES.Models
{
    public class OhtRailLine : SimObj
    {
        //<OhtRailLine _id = "L0001" _fromPoint_ID="P0001" _toPoint_ID="P0005" _speedLimit="1500" _isTwoWay="false" _isCurve="true" _disable="false"/>
        /*
         isTwoWay와 disable은 모두 false를 가지고 있으므로 생략한다.
         */
        private readonly string _fullId;
        private readonly OhtRailPoint _fromPoint;
        private readonly OhtRailPoint _toPoint;
        private readonly int _speedLimit;
        private readonly bool _isCurve;

        public OhtRailLine(uint id, string fullId, OhtRailPoint fromPoint, OhtRailPoint toPoint, int speedlimit, bool isCurve, string name ="") : base(id, name)
        {
            _fullId = fullId;
            _fromPoint = fromPoint;
            _toPoint = toPoint;
            _speedLimit = speedlimit;
            _isCurve = isCurve;
        }

        public OhtRailPoint GetFromPoint() {
            return _fromPoint;
        }
        public OhtRailPoint GetToPoint()
        {
            return _toPoint;
        }
        public override string ToString() => $"ID : {base.ID},  FullID: {_fullId}, from to: (from : {_fromPoint}, to : {_toPoint},  speedLimit : {_speedLimit}, isCurve : {_isCurve})";
    }
}
