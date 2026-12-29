using CarDES.Models;
using Simulation.Engine;
namespace CarDES
{
    public class MapNode : SimNode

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

            //foreach (var line in _railLineList) {
            //    Console.WriteLine($"{line.ToString()}");
            //}
        }

        public override void InitializeNode(EventCalendar evtCal)
        {
            base.InitializeNode(evtCal);
        }
    }
}
