using CarDES.Models;
using Simulation.Engine;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace CarDES
{

    internal class CreateCarNode : SimNode
    {
        public enum PortType
        {
            CREATE = 0,

        }
        private int _itemCount;
        private int _currentItemCount;
        private readonly List<OhtRailLineStation> _startStations = new();
        private readonly List<OhtRailLineStation> _allStations = new();
        private readonly Dictionary<string, OhtRailLine> _railLineList = new();


        public CreateCarNode(uint id, Dictionary<string, OhtRailLineStation> stations, Dictionary<string, OhtRailLine> RailLineList, string name = "") : base(id, name)
        {
            foreach (var station in stations)
            {
                _startStations.Add(station.Value);
                _allStations.Add(station.Value);
            }
            Random.Shared.Shuffle(CollectionsMarshal.AsSpan(_startStations));
            _railLineList = RailLineList;
        }
        public override void InitializeNode(EventCalendar evtCal)
        {
            base.InitializeNode(evtCal);
            //_itemCount = _allStations.Count;
            _itemCount = 1;

            _currentItemCount = 0;
            ScheduleAfter(0, (int)PortType.CREATE);
        }

        public override void InternalFunction(Time simTime, SimPort port)
        {
            switch ((PortType)port.PortType)
            {
                case PortType.CREATE:
                    if (_currentItemCount == _itemCount) break;

                    int lastIndex = _startStations.Count - 1;

                    if (lastIndex < 0) break;

                    OhtRailLineStation startStation = _startStations[lastIndex];
                    _startStations.RemoveAt(lastIndex);
                    OhtRailLineStation endStation;

                    do
                    {
                        int randomIndex = Random.Shared.Next(_allStations.Count);
                        endStation = _allStations[randomIndex];
                    }
                    while (EqualityComparer<OhtRailLineStation>.Default.Equals(startStation, endStation));

                    var car = new Car(id: (uint)_currentItemCount + 1, startPoint: startStation, endPoint: endStation);
                    PutCarOnRail(car, startStation, _startStations);
                    CreateRoute(car, startStation, endStation);

                    Console.WriteLine($"[{simTime,8}] {Name}: CarID : {car.ID} CarHEAD : {car.HeadLine.GetFullId()} CarTail : {car.TailLine.GetFullId()} and {car.TailLine.OcuppiedCar[0].ID} ");
                    car.CreateHistory(simTime);

                    _currentItemCount++;
                    ScheduleAfter(0, (int)PortType.CREATE);
                    break;
            }
        }

        /// <summary>
        /// 첫 최적경로 설정
        /// </summary>
        private void CreateRoute(Car car, OhtRailLineStation startStation, OhtRailLineStation endStation)
        {
            PathNode[] pathNodes = new PathNode[_railLineList.Count + 1];

            var startLine = car.HeadLine;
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
            Console.WriteLine($"startNode : {startLine}  endLineStation : {endStation.GetLine().GetFullId()}");
            foreach (var line in finalPath) {
                Console.WriteLine($"Route : {line.GetFullId()}");
            }


        }

        /// <summary>
        /// 랜덤으로 뽑은 Station에 차량을 두고 해당 Station과 인접한 station에 차량을 둘 수 있는 지 확인, 차량의 머리와 꼬리가 위치한 line을 설정
        /// </summary>
        private void PutCarOnRail(Car car, OhtRailLineStation startStation, List<OhtRailLineStation> startStations)
        {
            int remain = car.GetLength() + car.GetSafetyGap();
            OhtRailLine line = _railLineList[startStation.GetLine().GetFullId()];
            int startPos = startStation.GetDistanceFromStart();

            var queue = new Queue<(OhtRailLine line, int startPos, int remain)>();
            queue.Enqueue((line, startPos, remain));
            car.HeadLine = line;
            car.HeadPos = startPos;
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

                if (!currentLine.OcuppiedCar.Contains(car))
                {
                    currentLine.OcuppiedCar.Add(car);
                }
                if (!car.OnLines.ContainsKey(currentLine.GetFullId()))
                {
                    car.OnLines.Add(currentLine.GetFullId(), currentLine);
                }

                int nextRemain = CurrentRemain - (currentStartPos - tailPos);
                if (nextRemain <= 0)
                {
                    car.TailLine = line!;
                    car.TailPos = tailPos;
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
    }
}
