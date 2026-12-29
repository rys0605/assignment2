using CarDES.Models;
using Simulation.Engine;
using System.Runtime.InteropServices;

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
            _itemCount = stations.Count;
            _railLineList = RailLineList;
        }
        public override void InitializeNode(EventCalendar evtCal)
        {
            base.InitializeNode(evtCal);
            _itemCount = _allStations.Count;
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

                    Console.WriteLine($"[{simTime,8}] {Name}: CarID : {car.ID} CarHEAD : {car.HeadLine.GetFullId()} CarTail : {car.TailLine.GetFullId()} and {car.TailLine.OcuppiedCar[0].ID} ");
                    car.CreateHistory(simTime);

                    _currentItemCount++;
                    ScheduleAfter(0, (int)PortType.CREATE);
                    break;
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
            car.HeadLine = line;
            car.HeadPos = startPos;
            while (line != null)
            {
                int tailPos = Math.Max(0, startPos - remain);

                int removedCount = startStations.RemoveAll(st =>
                                               st.GetLine().ID == line.ID &&
                                               st.GetDistanceFromStart() >= tailPos &&
                                               st.GetDistanceFromStart() <= startPos);

                if (removedCount > 0)    
                {
                    Console.WriteLine($"[Line {line.ID}] 구간({tailPos}~{startPos})에서 {removedCount}개 스테이션 삭제됨");
                }

                line.OcuppiedCar.Add(car);
                car.OccupiedLines.Add(line.GetFullId(),line);

                remain -= (startPos - tailPos);
                if (remain <= 0) {
                    car.TailLine = line!;
                    car.TailPos = tailPos;
                }
                

                line = line.GetPreviousLine() ?? throw new ArgumentNullException(nameof(line), "연결된 뒷 라인이 없습니다!!");

                if (line != null)
                {
                    startPos = line.GetLineLength();
                }
            }
            
        }
    }
}
