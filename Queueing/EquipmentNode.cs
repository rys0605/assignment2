using Simulation.Engine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Queueing
{

    public class EquipmentNode : SimNode
    {
        
        public enum PortType
        {
            TAKEN = 0,
            CONSUME =1,
        }

        public int ProcessCount = 0;
        public EquipmentNode(uint id, string name = "") : base(id, name)
        {
        }

        public override void InitializeNode(EventCalendar evtCal)
        {
            base.InitializeNode(evtCal);
            ProcessCount = 0;
        }


        public override void ExternalFunction(Time simTime, SimPort port)
        {
            

            //queueing 작업 필요 
            switch ((PortType)port.PortType)
            {
                case PortType.TAKEN:
                    var part = port.GetParam<Part>("part");
                    Console.WriteLine($"Taken Part ID {part.GetId()} , processingTime : {part.GetProcessingTime()} part start  Time : {part.GetStartTime()}");
                    ScheduleAfter(2, (int)PortType.TAKEN);
                    break;
                case PortType.CONSUME:
                    Console.WriteLine("소비가 되었습니다. 하지만 관리를 하지 않아서 뭐가 소비된지는 몰라요 ㅠ");
                    break;
            }
        }
    }
}
