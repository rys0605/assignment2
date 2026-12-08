using Simulation.Engine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers;

namespace Queueing
{

    public class Conveyor : SimNode
    {
        public enum PortType
        {
            TAKEN = 0,
            WORKING = 1
        }

        private long _length;
        private double _speed;

        private bool _isConnected = false;
        private SimNode _start;
        private SimNode _end;

        public Conveyor(uint id, long length, double speed, string name = "") : base(id, name)
        {
            _length = length;
            _speed = speed;
        }

        public void Connect(SimNode start, SimNode end)
        {
            if (_isConnected)
            {
                throw new InvalidOperationException("[WARNING ]   Belt is already conneted!");
            }
            _start = start ?? throw new ArgumentNullException(nameof(start));
            _end = end ?? throw new ArgumentNullException(nameof(end));
            _isConnected = true;
        }
        public override void InitializeNode(EventCalendar evtCal)
        {
            base.InitializeNode(evtCal);

        }

        public override void InternalFunction(Time simTime, SimPort port)
        {
            switch ((PortType)port.PortType)
            {
                case PortType.WORKING:
                    if (port.Object is Part part)
                    {
                        Console.WriteLine($"[{simTime,8}] {Name}  : Conveyor moving is done Part ID #{part.GetId()}");
                        SendTo(_end, new SimPort((int)EquipmentNode.PortType.TAKEN).With("part", part));
                    }
                    break;
            }
        }

        public override void ExternalFunction(Time simTime, SimPort port)
        {
            switch ((PortType)port.PortType)
            {
                case PortType.TAKEN:
                    var part = port.GetParam<Part>("part");
                    Time time = Math.Round((double)(_length / _speed), 2);
                    SimPort PartPort = new SimPort((int)PortType.WORKING, part, this);
                    ScheduleAfter(time, PartPort);
                    break;
            }
        }
    }
}
