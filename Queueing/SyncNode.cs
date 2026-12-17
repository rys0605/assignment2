
using Simulation.Engine;
using System.Diagnostics;
using System.Timers;

namespace Queueing
{
    public class SyncNode : SimNode
    {
        public List<Part> EvenDoneList;
        public event Action<List<Part>> InitializeDrawing;
        private readonly double _interval;
        public double DoubleSpeed;
        //1초 기준 한 tick에 걸리는 시간  = 기준시간(1초) / 배속
        private readonly double _tickIntervalSec;
        public event Action<Time>? Tick;
        Stopwatch sw;
        public enum PortType
        {
            TAKEN = 0,
            TICK = 1
        }
        private readonly int _itemCount;
        private int processedCount = 0;
        public SyncNode(uint id, double interval, double doubleSpeed, int itemCount, string name = "") : base(id, name)
        {
            _itemCount = itemCount;
            EvenDoneList = new List<Part>(itemCount);
            _interval = interval;
            DoubleSpeed = doubleSpeed;
            _tickIntervalSec = (double)1.0 / DoubleSpeed;
        }

        public override void InitializeNode(EventCalendar evtCal)
        {
            base.InitializeNode(evtCal);

            ScheduleAfter(1, (int)PortType.TICK);
            sw = Stopwatch.StartNew();
        }
        public override void InternalFunction(Time simTime, SimPort port)
        {
            switch ((PortType)port.PortType)
            {

                case PortType.TICK:
                    if (sw.Elapsed.TotalSeconds > _tickIntervalSec)
                    {
                        Console.WriteLine($"[{simTime,8}] {Name}  Interval TICK!!stopwatch time : {sw.Elapsed.TotalSeconds} simTIme : {simTime} currentTIme : {DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff")}");
                        ScheduleAfter(_interval, (int)PortType.TICK);
                        sw.Restart();
                        break;
                    }
                    sw.Stop();

                    //배속에 따른 시간 흐름 
                    double multipleRemaining = _tickIntervalSec - sw.Elapsed.TotalSeconds;
                    Console.WriteLine($"[{simTime,8}] {Name}  Interval TICK!!stopwatch time : {sw.Elapsed.TotalSeconds} multipleRemaining: {multipleRemaining} ms + plus result {sw.Elapsed.TotalSeconds + multipleRemaining} ...  currentTIme : {DateTime.Now}");

                    //1초기준 슬립
                    int sleepMs = (int)((multipleRemaining - 0.020) * 1000);

                    if (sleepMs > 0)
                    {
                        Thread.Sleep(sleepMs);
                    }
                    else
                    {
                        SpinWait spin = new SpinWait();
                        while (sw.Elapsed.TotalSeconds < _tickIntervalSec)
                        {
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
