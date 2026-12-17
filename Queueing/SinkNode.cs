
using Simulation.Engine;
using System.Diagnostics;
using System.Timers;

namespace Queueing
{
    public class SinkNode : SimNode
    {
        public List<Part> EvenDoneList;
        public event Action<List<Part>> InitializeDrawing;
        private readonly double _interval;
        public event Action<Time>? Tick;
        Stopwatch sw;
        public enum PortType
        {
            TAKEN = 0,
            TICK = 1
        }
        private readonly int _itemCount;
        private int processedCount = 0;
        public SinkNode(uint id, double interval, int itemCount, string name = "") : base(id, name)
        {
            _itemCount = itemCount;
            EvenDoneList = new List<Part>(itemCount);
            _interval = interval;
        }

        public override void InitializeNode(EventCalendar evtCal)
        {
            base.InitializeNode(evtCal);

            ScheduleAfter(_interval, (int)PortType.TICK);
            sw = Stopwatch.StartNew();
        }
        public override void InternalFunction(Time simTime, SimPort port)
        {
            switch ((PortType)port.PortType)
            {
                
                case PortType.TICK:
                    if (sw.Elapsed.TotalSeconds > _interval) {
                        Console.WriteLine($"[{simTime,8}] {Name}  Interval TICK!!stopwatch time : {sw.Elapsed.TotalSeconds} simTIme : {simTime} currentTIme : {DateTime.Now}");
                        ScheduleAfter(_interval, (int)PortType.TICK);
                        sw.Restart();
                        break;
                    }
                    sw.Stop();
                    double remainingSec = (double)(_interval - sw.Elapsed.TotalSeconds);
                    Console.WriteLine($"[{simTime,8}] {Name}  Interval TICK!!stopwatch time : {sw.Elapsed.TotalSeconds} remainingSec: {remainingSec} ms + plus result {sw.Elapsed.TotalSeconds + remainingSec} ...  currentTIme : {DateTime.Now}");

                    int sleepMs = (int)((remainingSec - 0.020) * 1000);
                    
                    if (sleepMs > 0)
                        {
                            Thread.Sleep(sleepMs); //제어의 단위가 1ms가 최대 정수단위 까지 20ms이상인 애만 재우기
                        }
                    else {
                            SpinWait spin = new SpinWait();
                            while (sw.Elapsed.TotalSeconds < simTime) {
                                spin.SpinOnce();
                            }
                        }

                    ScheduleAfter(_interval, (int)PortType.TICK);
                    Tick?.Invoke(simTime);
                    sw = Stopwatch.StartNew();
                    break;
            }
        }

        public override void ExternalFunction(Time simTime, SimPort port)
        {
            switch ((PortType)port.PortType)
            {
                case PortType.TAKEN:

                    if (processedCount >= _itemCount)
                    {
                        throw new ArgumentOutOfRangeException(nameof(processedCount), $"The number of items exceeds the configured maximum limit ({processedCount})");
                    }
                    var part = port.GetParam<Part>("part");
                    processedCount++;
                    Console.WriteLine($"[{simTime,8}] {Name}  :[SINK TAKEND JOB FROM CONVEYOR]  Conveyor moving is done Part ID #{part.GetId()}");
                    if (processedCount == _itemCount) break;

                    break;
            }
        }
    }
}
