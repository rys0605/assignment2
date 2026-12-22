
using Simulation.Engine;
using System.Diagnostics;

namespace Queueing
{
    public class SyncNode : SimNode
    {
        public List<Part> EvenDoneList;
        public event Action<List<Part>> InitializeDrawing;
        private readonly double _interval;
        public double DoubleSpeed;
        //1초 기준 한 tick에 걸리는 시간  = 기준시간(1초) / 배속
        public double TickIntervalSec;
        public event Action<Time> Tick;
        public event Action<Part> PartArrived;
        Stopwatch sw;
        Stopwatch waitingWatch;
        private Time _currentSimTime;
        public enum PortType
        {
            TAKEN = 0,
            TICK = 1
        }
        private readonly int _itemCount;
        private int processedCount = 0;
        public SyncNode(uint id, double interval, double DoubleSpeed, int itemCount, string name = "") : base(id, name)
        {
            _itemCount = itemCount;
            EvenDoneList = new List<Part>(itemCount);
            _interval = interval;
            this.DoubleSpeed = DoubleSpeed;
            TickIntervalSec = (double)interval / this.DoubleSpeed;
            
        }

        public override void InitializeNode(EventCalendar evtCal)
        {
            base.InitializeNode(evtCal);

            ScheduleAfter(_interval, (int)PortType.TICK);
            sw = Stopwatch.StartNew();
            _currentSimTime = 0;
        }
        public Time GetCurrentTime() {
            return _currentSimTime;
        }
        public double GetInterval() {
            return _interval;
        }
        public override void InternalFunction(Time simTime, SimPort port)
        {
            switch ((PortType)port.PortType)
            {
                case PortType.TICK:
                    _currentSimTime = simTime;
                    if (sw.Elapsed.TotalSeconds > TickIntervalSec)
                    {
                        Console.WriteLine($"[{simTime,8}] {Name}  Interval TICK!!stopwatch time : {sw.Elapsed.TotalSeconds} simTIme : {simTime} currentTIme : {DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff")}");
                        ScheduleAfter(_interval, (int)PortType.TICK);
                        sw.Restart();
                        break;
                    }
                    sw.Stop();

                    double multipleRemaining = TickIntervalSec - sw.Elapsed.TotalSeconds;
                    Console.WriteLine($"[{simTime,8}] {Name}  Interval TICK!!stopwatch time : {sw.Elapsed.TotalSeconds} multipleRemaining: {multipleRemaining} ms + plus result {sw.Elapsed.TotalSeconds + multipleRemaining} ...  currentTIme : {DateTime.Now}");

                    int sleepMs = (int)((multipleRemaining - 0.020) * 1000);

                    SpinWait spin = new SpinWait();

                    waitingWatch= Stopwatch.StartNew();
                    while (waitingWatch.Elapsed.TotalSeconds < TickIntervalSec)
                    {
                        spin.SpinOnce();
                    }
                    waitingWatch.Stop();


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
                    part.EquipmentWorkEndTime = simTime;
                    PartArrived?.Invoke(part);
                    Console.WriteLine($"[{simTime,8}] {Name}  :[SINK TAKEND JOB FROM CONVEYOR]  Conveyor moving is done Part ID #{part.GetId()}");
                    if (processedCount == _itemCount) break;

                    break;
            }
        }
    }
}
