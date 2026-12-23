using CarDES.Models;
using Simulation.Engine;
namespace CarDES
{
    internal class MapNode : SimNode

    {
        private Dictionary<string, OhtRailPoint> _railPointList;
        private Dictionary<string, OhtRailLine> _railLineList;
        private Dictionary<string, OhtRailLineStation> _stationList;
        private Dictionary<uint, Zcu> _zcuList;

        public MapNode(uint id, Dictionary<string, OhtRailPoint> railPointList, Dictionary<string, OhtRailLine> railLineList,Dictionary<string, OhtRailLineStation> stationList,Dictionary<uint, Zcu> zcuList,string name = "") : base(id, name)
        {
            _railPointList = railPointList;
            _railLineList = railLineList;
            _stationList = stationList;
            _zcuList = zcuList;

            foreach (var point in _railPointList)
            {
                Console.WriteLine($"railPointList : {point.ToString()}");
            }
            foreach (var line in _railLineList)
            {
                Console.WriteLine($"railLIne : {line.ToString()}");
            }

            foreach (var point in _stationList)
            {
                Console.WriteLine($"stationList : {point.ToString()}");
            }
            foreach (var point in _zcuList)
            {
                Console.WriteLine($"zcuList : {point.ToString()}");
            }
        }

        public override void InitializeNode(EventCalendar evtCal)
        {
            base.InitializeNode(evtCal);
        }
    }
}
