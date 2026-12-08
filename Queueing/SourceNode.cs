using Simulation.Engine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Queueing
{

    public class SourceNode : SimNode
    {
        public enum PortType
        {
            CREATE = 0,
        }
        private readonly Time _interval;
        private readonly EquipmentNode _eq;
        private readonly Conveyor _conveyor;
        private readonly int _itemCount;

        public SourceNode(uint id, Time interval, int itemCount, EquipmentNode equipmentNode , string name = "") : base(id, name)
        {
            _interval = interval;
            _eq = equipmentNode;
            _itemCount = itemCount;

        }

        public SourceNode(uint id, Time interval, int itemCount, Conveyor srcConveyor, string name = "") : base(id, name)
        {
            _interval = interval;
            _conveyor = srcConveyor;
            _itemCount = itemCount;

        }
        Part Part;
        public uint TickCount { get; private set; }

        public override void InitializeNode(EventCalendar evtCal)
        {
            base.InitializeNode(evtCal);

            ScheduleAfter(_interval, (int)PortType.CREATE);//만들고 보내기 이벤트
        }

        public override void InternalFunction(Time simTime, SimPort port)
        {
            switch ((PortType)port.PortType)
            {
                case PortType.CREATE:
                    if (TickCount >= _itemCount) return;
                    TickCount++;
                    createPart();
                    Console.WriteLine($"[{simTime,8}] {Name}: Source가 만들어준 Part #{TickCount} | part 객체 partId : {Part.GetId()}  processing TIme : {Part.GetProcessingTime()} : CONSUME Sent TIme : {Part.GetSentTime()}");
                    ScheduleAfter(_interval, (int)PortType.CREATE);
                    //SendTo(_eq, new SimPort((int)EquipmentNode.PortType.TAKEN).With("part", GetPart()));
                    SendTo(_conveyor, new SimPort((int)EquipmentNode.PortType.TAKEN).With("part", GetPart()));
                    ClearPart();
                    break;
            }
        }

        private Part createPart() {

            Random ran = new Random();
            int processingTime = ran.Next(3, 30);
            Part = new Part(TickCount, processingTime, (int)TickCount * 2, "");

            return Part;
        }
        private Part GetPart() {
            return Part;
        }

        private void ClearPart() {
            Part = null;
        }
    }
}
