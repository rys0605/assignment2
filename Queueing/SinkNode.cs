
using Simulation.Engine;
using System.Diagnostics;

namespace Queueing
{
    public class SinkNode : SimNode
    {
        public List<Part> EvenDoneList;
        public event Action<List<Part>> InitializeDrawing;
        public enum PortType
        {
            TAKEN = 0
        }
        private readonly int _itemCount;
        private int processedCount = 0;
        public SinkNode(uint id, int itemCount, string name = "") : base(id, name)
        {
            _itemCount = itemCount;
            EvenDoneList = new List<Part>(itemCount);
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
                    part.EndTime = simTime;
                    EvenDoneList.Add(part);
                    processedCount++;
                    Console.WriteLine($"[{simTime,8}] {Name}  :[SINK TAKEND JOB FROM CONVEYOR]  Conveyor moving is done Part ID #{part.GetId()}");
                    if (processedCount == _itemCount) {
                        InitializeDrawing?.Invoke(EvenDoneList);
                    }
                    
                    break;
            }
        }
    }
}
