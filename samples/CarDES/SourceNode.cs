using CarDES.Models;
using Simulation.Engine;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace CarDES
{
    internal class SourceNode : SimNode
    {
        public enum PortType
        {
            CREATE = 0,

        }
        private int _itemCount;
        private int _currentItemCount;
        private readonly List<OhtRailLineStation> _startNodes = new();
        private readonly List<OhtRailLineStation> _allNodes = new();
        
        public SourceNode(uint id, Dictionary<string, OhtRailLineStation> stations, string name = "") : base(id, name)
        {
            foreach (var station in stations) {
                _startNodes.Add(station.Value);
                _allNodes.Add(station.Value);
            }
            Random.Shared.Shuffle(CollectionsMarshal.AsSpan(_startNodes));
            Random.Shared.Shuffle(CollectionsMarshal.AsSpan(_allNodes));
        }
        public override void InitializeNode(EventCalendar evtCal)
        {
            base.InitializeNode(evtCal);
            _itemCount = 70;
            _currentItemCount = 0;
            ScheduleAfter(0, (int)PortType.CREATE);
        }

        public override void InternalFunction(Time simTime, SimPort port)
        {
            switch ((PortType)port.PortType)
            {
                case PortType.CREATE:
                    if (_currentItemCount == _itemCount) break;

                    int lastIndex = _startNodes.Count - 1;
                    if (lastIndex < 0) throw new ArgumentException("Station의 갯수가 0보다 작을 수는 없습니다");
                    OhtRailLineStation startNode = _startNodes[lastIndex];
                    _startNodes.RemoveAt(lastIndex);

                    OhtRailLineStation endNode;
                    do
                    {
                        int randomIndex = Random.Shared.Next(_allNodes.Count);
                        endNode = _allNodes[randomIndex];
                    }
                    while (EqualityComparer<OhtRailLineStation>.Default.Equals(startNode, endNode));

                    var pickedItems = _startNodes.Take(1);

                    var car = CreateCar(_currentItemCount + 1, startNode, endNode);
                    CarHistory history = new(simTime, new[] { startNode.GetLine() }, startNode.GetXPosition(), startNode.GetYPosition());
                    car.Addhistory(history);

                    car.ViewHistory();

                    _currentItemCount++;
                    ScheduleAfter(0, (int)PortType.CREATE);
                    break;
            }
        }

        private static Car CreateCar(int id, OhtRailLineStation startPoint, OhtRailLineStation endPoint)
        {
            return new Car(id: (uint)id, startPoint : startPoint, endPoint : endPoint);
        }
    }
}
