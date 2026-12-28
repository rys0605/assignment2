using Simulation.Engine;

namespace CarDES.Models
{

    public record CarHistory(Time CurrentSimTime, OhtRailLine CarHeadLine, OhtRailLine CarTailLine, CarEventType Type);
    public enum CarEventType
    {
        CREATE,
        ENTERLINE,
        LEAVELINE
    }

    internal class Car : SimObj
    {
        private readonly int _length = 800;
        private readonly int _speed = 1500;
        private readonly int _safetyGap = 20;
        private readonly OhtRailLineStation _startPoint;
        private readonly OhtRailLineStation _endPoint;
        public OhtRailLine HeadLine { get; set; }
        public OhtRailLine TailLine { get; set; }
        private List<CarHistory> _history = new();
        public Car(uint id, OhtRailLineStation startPoint, OhtRailLineStation endPoint, string name = "") : base(id, name)
        {
            _startPoint = startPoint;
            _endPoint = endPoint;
        }
        public int GetLength()
        {
            return _length;
        }
        public int GetSafetyGap()
        {
            return _safetyGap;
        }
        public void Addhistory(CarHistory history)
        {
            _history.Add(history);
        }
        public void ViewHistory()
        {
            foreach (var history in _history)
            {
                Console.WriteLine($"[{history.CurrentSimTime,8}] {Name}: CREATE Car  #{history.ToString()}");
            }
        }
        public override string ToString() => $"ID : {base.ID},  startPoint: {_startPoint.GetFullId()}, endPoint: ({_endPoint.GetFullId()})";

        internal void CreateHistory(Time simTime)
        {
            var history = new CarHistory(simTime, HeadLine, TailLine, CarEventType.CREATE);
            _history.Add(history);
        }
    }
}
