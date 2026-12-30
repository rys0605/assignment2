using CarDES.Models;
using Simulation.Engine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;

namespace CarDES
{
    public class MoveNode : SimNode
    {
        public enum PortType
        {
            START_MOVE = 0,
            EXIT = 1,
            ENTER = 2,
            MOVE = 3
        }
        public MoveNode(uint id, string name = "") : base(id, name)
        {
        }

        public override void InitializeNode(EventCalendar evtCal)
        {
            base.InitializeNode(evtCal);
        }
        public override void InternalFunction(Time simTime, SimPort port)
        {
            switch ((PortType)port.PortType)
            {
                case PortType.EXIT:
                    if (port.Object is Car exitedCar)
                    {
                        var exitedLine = exitedCar.HeadLine;

                        exitedCar.currentRoute++;
                        if (exitedCar.currentRoute >= exitedCar.Route.Count)
                        {
                            throw new InvalidOperationException(
    $"다음 경로를 조회할 수 없습니다. 이미 마지막 경로에 도달했거나 인덱스가 초과되었습니다. (Index: {exitedCar.currentRoute}/{exitedCar.Route.Count})"
                            );
                        }

                        var routeNextLine = exitedCar.Route[exitedCar.currentRoute];
                        var nextLine = exitedCar.HeadLine.FindNextLine(routeNextLine)
                 ?? throw new InvalidOperationException($"인접 경로가 없습니다. (현재: {exitedCar.HeadLine.ID}, 지정된 다음 경로: {routeNextLine.ID})");

                        exitedCar.HeadLine = nextLine;
                        exitedCar.HeadPos = 0;

                        SimPort enterPort = new SimPort((int)PortType.ENTER, exitedCar);
                        Console.WriteLine($"[{simTime,8}] {Name}  : car EXITED LINE {exitedLine.ID} car NEXT LINE IS {nextLine.ID}");
                        ScheduleAfter(0, enterPort);
                    }
                    break;

                case PortType.ENTER:
                    if (port.Object is Car enteredCar)
                    {
                        Console.WriteLine($"[{simTime,8}] {Name}  : car ENTERED Line {enteredCar.HeadLine.GetFullId()} ");

                        if (TryGetArrivalTick(enteredCar, out double endTick))
                        {
                            Console.WriteLine($"HELLO IT Arrived LINE ! {enteredCar.GetEndpoint().GetLine().ID} and the POINT ID : {enteredCar.GetEndpoint().ID}");
                            //endTick뒤에 이벤트 종료 (도착했으니까)
                            return;
                        }

                        var tick = ToNextLine(enteredCar);

                        SimPort exitPort = new SimPort((int)PortType.EXIT, enteredCar);
                        ScheduleAfter(tick, exitPort);
                    }
                    break;

                case PortType.MOVE:
                    if (port.Object is Car MoveCar)
                    {
                        //머리시간 측정
                        double movingHeadDistance = MoveCar.HeadLine.GetLineLength() - MoveCar.HeadPos;
                        double HeadTick = Math.Round(movingHeadDistance / MoveCar.GetSpeed(), 2);

                        //꼬리시간 측정
                        double movingTailDistance = MoveCar.TailLine.GetLineLength() - MoveCar.TailPos;
                        double TailTick = Math.Round(movingTailDistance / MoveCar.GetSpeed(), 2);

                        //두 시간 비교
                        if (HeadTick <= TailTick)
                        {
                            //다음 머리로 이동해야됨
                            MoveCar.currentRoute++;
                            if (MoveCar.currentRoute >= MoveCar.Route.Count)
                            {
                                throw new InvalidOperationException(
        $"다음 경로를 조회할 수 없습니다. 이미 마지막 경로에 도달했거나 인덱스가 초과되었습니다. (Index: {MoveCar.currentRoute}/{MoveCar.Route.Count})"
                                );
                            }

                            var routeNextLine = MoveCar.Route[MoveCar.currentRoute];
                            var nextLine = MoveCar.HeadLine.FindNextLine(routeNextLine)
                     ?? throw new InvalidOperationException($"인접 경로가 없습니다. (현재: {MoveCar.HeadLine.ID}, 지정된 다음 경로: {routeNextLine.ID})");

                            MoveCar.HeadLine = nextLine;
                            MoveCar.HeadPos = 0;

                            // 꼬리도 이동(꼬리는 무조건 나가지는 않음 어짜피 머리가 먼저 빠져나가는게 실행되는거니까)
                            MoveCar.TailPos += movingHeadDistance;

                            //move이벤트 등록
                            SimPort exitPort = new SimPort((int)PortType.EXIT, MoveCar);
                            ScheduleAfter(HeadTick, exitPort);
                        }
                        else
                        { //꼬리 먼저 이동 
                            //move이벤트 등록
                        }
                    }
                    break;
            }
        }

        public override void ExternalFunction(Time simTime, SimPort port)
        {
            var car = port.GetParam<Car>("Car");

            if (TryGetArrivalTick(car, out double endTick))
            {
                Console.WriteLine($"HELLO IT Arrived LINE ! {car.GetEndpoint().GetLine().ID} and the POINT ID : {car.GetEndpoint().ID}");
                //endTick뒤에 이벤트 종료 (도착했으니까)
                return;
            }

            var needTick = ToNextLine(car);
            SimPort exitCar = new SimPort((int)PortType.EXIT, car);
            ScheduleAfter(needTick, exitCar);
        }
        private bool TryGetArrivalTick(Car car, out double endTick)
        {
            endTick = 0;
            if (car.GetEndpoint().GetLine().ID == car.HeadLine.ID)
            {
                var endLineStation = car.GetEndpoint();
                double length = endLineStation.GetDistanceFromStart() - car.HeadPos;

                endTick = Math.Round(length / car.GetSpeed(), 2);
                return true;
            }
            return false;
        }
        private double ToNextLine(Car car)
        {
            double currentPos = car.HeadPos;
            double movingDistance = car.HeadLine.GetLineLength() - currentPos;

            double needTick = Math.Round(movingDistance / car.GetSpeed(), 2);
            return needTick;
        }
    }
}
