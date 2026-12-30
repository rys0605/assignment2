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
        /// <summary>
        /// 랜덤으로 뽑은 Station에 차량을 두고 해당 Station과 인접한 station에 차량을 둘 수 있는 지 확인, 차량의 머리와 꼬리가 위치한 line을 설정
        /// </summary>
        public void PutCarOnRail(OhtRailLineStation startStation, List<OhtRailLineStation> startStations, Dictionary<string, OhtRailLine> railLineList)
        {
            int remain = GetLength() + GetSafetyGap();
            OhtRailLine line = railLineList[startStation.GetLine().GetFullId()];
            int startPos = startStation.GetDistanceFromStart();

            var queue = new Queue<(OhtRailLine line, int startPos, int remain)>();
            queue.Enqueue((line, startPos, remain));
            HeadLine = line;
            HeadPos = startPos;

            while (queue.Count > 0)
            {
                var (currentLine, currentStartPos, CurrentRemain) = queue.Dequeue();

                int tailPos = Math.Max(0, currentStartPos - CurrentRemain);

                int removedCount = startStations.RemoveAll(st =>
                                               st.GetLine().ID == currentLine.ID &&
                                               st.GetDistanceFromStart() >= tailPos &&
                                               st.GetDistanceFromStart() <= startPos);

                if (removedCount > 0)
                {
                    Console.WriteLine($"[Line {line.ID}] 구간({tailPos}~{startPos})에서 {removedCount}개 스테이션 삭제됨");
                }

                if (!currentLine.OcuppiedCar.Contains(this))
                {
                    currentLine.OcuppiedCar.Add(this);
                }

                int nextRemain = CurrentRemain - (currentStartPos - tailPos);

                if (nextRemain == 0)
                {
                    TailLine = line!;
                    TailPos = tailPos;
                    continue;
                }

                var prevLines = currentLine.GetPreviousLines();
                if (prevLines == null || prevLines.Count == 0) break;

                foreach (var prev in prevLines)
                {
                    queue.Enqueue((prev, prev.GetLineLength(), nextRemain));
                }
            }
        }

        //아래코드들은 모두 Car로 옮겨야 함 해당 클래스는 이벤트 관련한 것만 
        /// <summary>
        /// 첫 최적경로 설정
        /// </summary>
        public void CreateRoute(OhtRailLineStation startStation, OhtRailLineStation endStation, Dictionary<string, OhtRailLine> railLineList)
        {
            PathNode[] pathNodes = new PathNode[railLineList.Count + 1];

            var startLine = HeadLine;
            pathNodes[startLine.ID] = new PathNode(0, startLine);

            var pq = new PriorityQueue<OhtRailLine, int>();
            pq.Enqueue(startLine, startLine.GetLineLength() - startStation.GetDistanceFromStart());

            while (pq.TryDequeue(out var currentLine, out var currentCost))
            {
                var nextLines = currentLine.GetNextLines();

                if (currentLine.ID == endStation.GetLine().ID)
                    break;

                if (nextLines == null || nextLines.Count == 0)
                    continue;


                foreach (var nextLine in nextLines)
                {
                    int edgeCost = (nextLine.ID == endStation.GetLine().ID)
                        ? endStation.GetDistanceFromStart()
                        : nextLine.GetLineLength();

                    int newCost = currentCost + edgeCost;

                    if (pathNodes[nextLine.ID] == null || newCost < pathNodes[nextLine.ID].Cost)
                    {
                        pathNodes[nextLine.ID] = new PathNode(newCost, currentLine);
                        pq.Enqueue(nextLine, newCost);
                    }
                }
            }

            List<OhtRailLine> finalPath = new List<OhtRailLine>();
            OhtRailLine traceLine = endStation.GetLine();

            while (traceLine != null)
            {
                finalPath.Add(traceLine);
                if (traceLine.ID == startLine.ID) break;
                traceLine = pathNodes[traceLine.ID].PrevLine!;
            }

            finalPath.Reverse();

            if (HeadLine != TailLine)
            {
                finalPath.Insert(0, TailLine);
                RouteHeadIndex++;
            }
            Route = finalPath;
        }

        public override string ToString() => $"ID : {base.ID},  startPoint: {_startPoint.GetFullId()}, endPoint: ({_endPoint.GetFullId()})";
    }
}
