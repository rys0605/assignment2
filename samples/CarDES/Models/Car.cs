using Simulation.Engine;
using System.Dynamic;

namespace CarDES.Models
{


    public enum CarEventType
    {
        CREATE,
        ENTERLINE,
        LEAVELINE
    }

    public class Car : SimObj
    {
        private readonly int _length = 800;
        private readonly int _speed = 1500;
        private readonly int _safetyGap = 20;
        private readonly OhtRailLineStation _startPoint;
        private readonly OhtRailLineStation _endPoint;
        public OhtRailLine HeadLine { get; set; }
        public OhtRailLine TailLine { get; set; }
        public double HeadPos { get; set; }
        public double TailPos { get; set; }
        private List<CarHistory> _histories = new();
        public Dictionary<string, OhtRailLine> OnLines = new();
        public List<OhtRailLine> Route = new();
        public int currentRoute = 0;
        public Car(uint id, OhtRailLineStation startPoint, OhtRailLineStation endPoint, string name = "") : base(id, name)
        {
            _startPoint = startPoint;
            _endPoint = endPoint;
        }

        public OhtRailLineStation GetEndpoint() {
            return _endPoint;
        }
        public int GetSpeed()
        {
            return _speed;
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
            _histories.Add(history);
        }
        public void ViewHistory()
        {
            foreach (var history in _histories)
            {
                Console.WriteLine($"[{history.CurrentSimTime,8}] {Name}: CREATE Car  #{history.ToString()}");
            }
        }
        internal void CreateHistory(Time simTime)
        {
            var history = new CarHistory(simTime, HeadLine, HeadPos, TailLine, TailPos, CarEventType.CREATE);
            _histories.Add(history);
        }
        public override string ToString() => $"ID : {base.ID},  startPoint: {_startPoint.GetFullId()}, endPoint: ({_endPoint.GetFullId()})";

       
    }
}
