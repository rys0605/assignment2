using CarDES.Models;
using Simulation.Engine;
namespace CarDES
{
    internal class MapNode : SimNode

    {
        private Dictionary<string, OhtRailPoint> _railPointList;
        private Dictionary<string, OhtRailLine> _railLineList;

        public MapNode(uint id, Dictionary<string, OhtRailPoint> railPointList, Dictionary<string, OhtRailLine> railLineList,string name = "") : base(id, name)
        {
            _railPointList = railPointList;
            _railLineList = railLineList;

            foreach(var line in _railLineList) {
                Console.WriteLine($"railLIne : {line.ToString()}");
            }

            foreach (var point in _railPointList)
            {
                Console.WriteLine($"railPointList : {point.ToString()}");
            }
        }

        public override void InitializeNode(EventCalendar evtCal)
        {
            base.InitializeNode(evtCal);
        }
    }
}
