using Simulation.Engine;
using System.Dynamic;
using System.Net;
using static CarDES.MoveNode;

namespace CarDES.Models
{


   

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
        public int RouteHeadIndex = 0;
        public int RouteTailIndex = 0;
        public Car(uint id, OhtRailLineStation startPoint, OhtRailLineStation endPoint, string name = "") : base(id, name)
        {
            _startPoint = startPoint;
            _endPoint = endPoint;
        }

        public OhtRailLineStation GetEndpoint()
        {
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
        public void ViewHistory()
        {
            foreach (var history in _histories)
            {
                Console.WriteLine($"[{history.CurrentSimTime,8}] {Name}: CREATE Car  #{history.ToString()}");
            }
        }
        public void CreateHistory(Time simTime)
        {
            var history = new CarHistory(simTime, HeadLine, HeadPos, TailLine, TailPos, CarEventType.CREATE);
            _histories.Add(history);
        }


        public Time AdvanceLine(Time simTime)
        {
            double movingHeadDistance = (HeadLine == _endPoint.GetLine() ? _endPoint.GetDistanceFromStart() - HeadPos : HeadLine.GetLineLength() - HeadPos) ;
            double HeadTick = Math.Round(movingHeadDistance / GetSpeed(), 2);

            double movingTailDistance = TailLine.GetLineLength() - TailPos;
            double TailTick = Math.Round(movingTailDistance / GetSpeed(), 2);

            if (HeadTick <= TailTick)
            {
                if (HeadLine == _endPoint.GetLine())
                {
                    HeadPos += movingHeadDistance;
                    TailPos += movingHeadDistance;

                    return HeadTick;
                }
                RouteHeadIndex++;

                if (RouteHeadIndex >= Route.Count)
                {
                    throw new InvalidOperationException(
       $"다음 경로를 조회할 수 없습니다. 이미 마지막 경로에 도달했거나 인덱스가 초과되었습니다. (Index: {RouteHeadIndex}/{Route.Count})"
                               );
                }

                var routeNextLine = Route[RouteHeadIndex];
                var nextLine = HeadLine.FindNextLine(routeNextLine)
         ?? throw new InvalidOperationException($"머리와 인접 경로가 없습니다. (현재: {HeadLine.ID}, 지정된 다음 경로: {routeNextLine.ID})");

                HeadLine = nextLine;
                HeadPos = 0;
                TailPos += movingHeadDistance;

                CarHistory history = new CarHistory(simTime, HeadLine, HeadPos, TailLine, TailPos, CarEventType.HEAD_ENTER);
                _histories.Add(history);

                return HeadTick;
            }
            else
            {
                RouteTailIndex++;

                if (RouteTailIndex >= Route.Count)
                {
                    throw new InvalidOperationException(
       $"다음 경로를 조회할 수 없습니다. 이미 마지막 경로에 도달했거나 인덱스가 초과되었습니다. (Index: {RouteTailIndex}/{Route.Count})"
                               );
                }

                var NextTailLine = Route[RouteTailIndex];
                var nextLine = TailLine.FindNextLine(NextTailLine)
         ?? throw new InvalidOperationException($"꼬리와 인접한 경로가 없습니다. (현재: {TailLine.ID}, 지정된 다음 경로: {NextTailLine.ID})");

                TailLine = nextLine;
                TailPos = 0;
                HeadPos += movingTailDistance;

                CarHistory history = new CarHistory(simTime, HeadLine, HeadPos, TailLine, TailPos, CarEventType.TAIL_LEAVE);
                _histories.Add(history);
                return TailTick;
            }

        }

        public bool isArrvied(Time simTime)
        {
            if (HeadLine == _endPoint.GetLine() && HeadPos == _endPoint.GetDistanceFromStart()) {
                CarHistory history = new CarHistory(simTime, HeadLine, HeadPos, TailLine, TailPos, CarEventType.ARRIVED);
                _histories.Add(history);
                return true;
            }
            return false;
        }
        public override string ToString() => $"ID : {base.ID},  startPoint: {_startPoint.GetFullId()}, endPoint: ({_endPoint.GetFullId()})";
    }
}
