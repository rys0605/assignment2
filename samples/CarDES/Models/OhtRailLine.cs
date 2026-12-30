using Simulation.Engine;
using System;
using System.Collections.Generic;
using System.Dynamic;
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
        private List<OhtRailLine>? _nextLine = new();
        private List<OhtRailLine>? _previousLine =new();
        private readonly int _lineLength;
        public List<Car> OcuppiedCars = new();
        private readonly List<LineHistory> _histories = new();
        

        public OhtRailLine(uint id, string fullId, OhtRailPoint fromPoint, OhtRailPoint toPoint, int lineLength,int speedlimit, bool isCurve, string name ="") : base(id, name)
        {
            _fullId = fullId;
            _fromPoint = fromPoint;
            _toPoint = toPoint;
            _lineLength = lineLength;
            _speedLimit = speedlimit;
            _isCurve = isCurve;


        }
        public int GetLineLength() {
            return _lineLength;
        }
        public string GetFullId() {
            return _fullId;
        }
        public OhtRailPoint GetFromPoint() {
            return _fromPoint;
        }
        public OhtRailPoint GetToPoint()
        {
            return _toPoint;
        }
        public void SetPreviousLines(List<OhtRailLine> previousLine)
        {
            _previousLine = previousLine;
        }
        public List<OhtRailLine>? GetPreviousLines() {
            return _previousLine;
        }

        public void SetNextLines(List<OhtRailLine> nextLine)
        {
            _nextLine = nextLine;
        }
        public List<OhtRailLine>? GetNextLines()
        {
            return _nextLine;
        }

        public OhtRailLine? FindNextLine(OhtRailLine targetLine)
        {
            return _nextLine?.FirstOrDefault(line => line.ID == targetLine.ID);
        }

        public void AddHistory(LineHistory history) {
            _histories.Add(history);
        }

        public override string ToString() => $"ID : {base.ID},  FullID: {_fullId}, from: (from : {_fromPoint.GetFullId()}, to : {_toPoint.GetFullId()}, LineLength : {_lineLength}, speedLimit : {_speedLimit}, isCurve : {_isCurve} PreviousLine :  {(_previousLine != null ? string.Join(", ", _previousLine.Select(x => x.GetFullId())) : "None")}  NextLine:  {(_nextLine != null ? string.Join(", ", _nextLine.Select(x => x.GetFullId())) : "None")})";

        internal List<LineHistory>? GetHistory()
        {
            return _histories;
        }
    }
}
