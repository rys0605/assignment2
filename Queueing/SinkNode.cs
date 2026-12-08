
using Simulation.Engine;

namespace Queueing
{
    class SinkNode : SimNode
    {
        public enum PortType
        {
            TAKEN = 0
        }

        public SinkNode(uint id, string name = "") : base(id, name)
        {
        }

        public override void InitializeNode(EventCalendar evtCal)
        {
            base.InitializeNode(evtCal);

        }

        public override void ExternalFunction(Time simTime, SimPort port)
        {
            switch ((PortType)port.PortType)
            {
                case PortType.TAKEN:
                    var part = port.GetParam<Part>("part");
                    Console.WriteLine($"[{simTime,8}] {Name}  :[SINK TAKEND JOB FROM CONVEYOR]  Conveyor moving is done Part ID #{part.GetId()}");
                    break;
            }
        }
    }
}
