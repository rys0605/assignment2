using CarDES.Models;
using Simulation.Engine;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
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
        private readonly Dictionary<string, OhtRailLineStation> _stations;
        public SourceNode(uint id, Dictionary<string, OhtRailLineStation> stations, string name = "") : base(id, name)
        {
            _stations = stations;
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
                    var car = CreateCar(_currentItemCount +1);

                    Console.WriteLine($"[{simTime,8}] {Name}: CREATE ITEM  #{car.ID}");

                    _currentItemCount++;
                    ScheduleAfter(0, (int)PortType.CREATE);
                    break;
            }
        }

        private Car CreateCar(int id) {
            return new Car(id : (uint)id);
        }
    }
}
