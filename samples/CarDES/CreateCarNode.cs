using CarDES.Models;
using Simulation.Engine;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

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
            Random.Shared.Shuffle(CollectionsMarshal.AsSpan(_allStations));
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
                    CheckStartStation(car, startStation, _startStations);
                    //해당 위치에 넣고 또 못놓는 경우 제거하기

                    Console.WriteLine($"[{simTime,8}] {Name}: CarID : {car.ID}");
                    _currentItemCount++;
                    ScheduleAfter(0, (int)PortType.CREATE);
                    break;
            }
        }

        private void CheckStartStation(Car car, OhtRailLineStation startStation, List<OhtRailLineStation> startStations)
        {

            int remain = car.GetLength() + car.GetSafetyGap();

            OhtRailLine line = _railLineList[startStation.GetLine().GetFullId()];
            int endPos = startStation.GetDistanceFromStart();

            while (remain > 0 && line != null)
            {
                int startPos = Math.Max(0, endPos - remain);

                int removedCount = startStations.RemoveAll(st =>
                                               st.GetLine().ID == line.ID &&
                                               st.GetDistanceFromStart() >= startPos &&
                                               st.GetDistanceFromStart() <= endPos);

                if (removedCount > 0)
                {
                    Console.WriteLine($"[Line {line.ID}] 구간({startPos}~{endPos})에서 {removedCount}개 스테이션 삭제됨");
                }

                remain -= (endPos - startPos);

                line = line.GetPreviousLine() ?? throw new ArgumentNullException(nameof(line), "연결된 뒷 라인이 없습니다!!");

                if (line != null)
                {
                    endPos = line.GetLineLength();
                }
            }

        }
    }
}
