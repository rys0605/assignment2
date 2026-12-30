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
        public enum CarPart
        {
            HEAD,
            TAIL
        }
        public enum PortType
        {
            MOVE = 0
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
               case PortType.MOVE:
                    if (port.Object is Car MoveCar)
                    {
                        if (MoveCar.isArrvied(simTime))
                        {
                            Console.WriteLine($"HELLO IT Arrived LINE ! {MoveCar.GetEndpoint().GetLine().ID} and the POINT ID : {MoveCar.GetEndpoint().ID}");
                            return;
                        }
                        
                        var tick = MoveCar.AdvanceLine();
                        Console.WriteLine($"[{simTime,8}] {Name}: CarMoved!CAR HEADPOS  {MoveCar.HeadPos}");
                        SimPort MovingCar = new SimPort((int)PortType.MOVE, MoveCar);
                        ScheduleAfter(tick, MovingCar);
                    }
                    break;
            }
        }

        public override void ExternalFunction(Time simTime, SimPort port)
        {
            var car = port.GetParam<Car>("Car");
            SimPort TakenCar = new SimPort((int)PortType.MOVE, car);
            ScheduleAfter(0, TakenCar);
        }
    }
}
