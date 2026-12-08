
using Simulation.Engine;

namespace Queueing
{
    public class SinkNode : SimNode
    {
        public List<Part> EventList;
        public enum PortType
        {
            TAKEN = 0
        }
        private readonly int _itemCount;
        private int processedCount = 0;
        public SinkNode(uint id, int itemCount, string name = "") : base(id, name)
        {
            _itemCount = itemCount;
            EventList = new List<Part>(itemCount);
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

                    if (processedCount >= _itemCount) {
                        throw new ArgumentOutOfRangeException(nameof(processedCount), $"The number of items exceeds the configured maximum limit ({processedCount})");
                    }
                    var part = port.GetParam<Part>("part");
                    EventList.Add(part);
                    processedCount++;
                    Console.WriteLine($"[{simTime,8}] {Name}  :[SINK TAKEND JOB FROM CONVEYOR]  Conveyor moving is done Part ID #{part.GetId()}");
                    break;
            }
        }
    }
}
