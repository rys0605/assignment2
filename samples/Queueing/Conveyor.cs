using Simulation.Engine;
using System.Diagnostics;


namespace Queueing
{

    public class Conveyor : SimNode
    {
        public enum PortType
        {
            TAKEN = 0,
            DONE = 1
        }

        private readonly int _length;
        private readonly int _speed;

        private bool _isConnected = false;
        private SimNode _start;
        private SimNode _end;
        private string _startName;
        private string _endName;
        
        public Conveyor(uint id, int length, int speed, string name = "") : base(id, name)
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
            _startName = _start.Name;
            _end = end ?? throw new ArgumentNullException(nameof(end));
            _endName = _end.Name;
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
                case PortType.DONE:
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
                    SimPort PartPort = new SimPort((int)PortType.DONE, part, this);
                    ScheduleAfter(time, PartPort);

                    break;
            }
        }

        public string GetStartNodeName() {
            return _startName;
        }
        public string GetEndNodeName() {
            return _endName;
        }
        public int GetSpeed() {
            return _speed;
        }
        public int GetLength() {
            return _length;
        }
    }
}
