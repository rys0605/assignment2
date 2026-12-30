using CarDES.Models;
using Simulation.Engine;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace CarDES
{

    internal class CreateCarNode : SimNode
    {
        public enum PortType
        {
            CREATE = 0,

        }
        private int _itemCount;
        private int _currentItemCount;
        private readonly List<OhtRailLineStation> _startStations = new();
        private readonly List<OhtRailLineStation> _allStations = new();
        private readonly Dictionary<string, OhtRailLine> _railLineList = new();
        private readonly SimNode _moveNode;

        public CreateCarNode(uint id, Dictionary<string, OhtRailLineStation> stations, Dictionary<string, OhtRailLine> RailLineList, SimNode MoveNode,string name = "") : base(id, name)
        {
            foreach (var station in stations)
            {
                _startStations.Add(station.Value);
                _allStations.Add(station.Value);
            }
            Random.Shared.Shuffle(CollectionsMarshal.AsSpan(_startStations));
            _railLineList = RailLineList;
            _moveNode = MoveNode;
        }
        public override void InitializeNode(EventCalendar evtCal)
        {
            base.InitializeNode(evtCal);
            //_itemCount = _allStations.Count;
            _itemCount = 2;

            _currentItemCount = 0;
            ScheduleAfter(0, (int)PortType.CREATE);
        }

        public override void InternalFunction(Time simTime, SimPort port)
        {
            switch ((PortType)port.PortType)
            {
                case PortType.CREATE:
                    if (_currentItemCount == _itemCount) break;

                    int lastIndex = _startStations.Count - 1;

                    if (lastIndex < 0) break;

                    OhtRailLineStation startStation = _startStations[lastIndex];
                    _startStations.RemoveAt(lastIndex);
                    OhtRailLineStation endStation;

                    do
                    {
                        int randomIndex = Random.Shared.Next(_allStations.Count);
                        endStation = _allStations[randomIndex];
                    }
                    while (EqualityComparer<OhtRailLineStation>.Default.Equals(startStation, endStation));

                    var car = new Car(id: (uint)_currentItemCount + 1, startPoint: startStation, endPoint: endStation);

                    car.PutCarOnRail(startStation, _startStations, _railLineList);
                    car.CreateRoute(startStation, endStation, _railLineList);
                    car.CreateHistory(simTime);

                    _currentItemCount++;
                    SendTo(_moveNode, new SimPort((int)MoveNode.PortType.MOVE).With("Car", car));
                    ScheduleAfter(0, (int)PortType.CREATE);
                    break;
            }
        }

    }
}
