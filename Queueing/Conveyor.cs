using Simulation.Engine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Queueing
{

    public class Conveyor : SimNode
    {
        public enum PortType
        {
            TAKEN = 0,
        }

        //m/s 미터퍼 세컨드 length는 metre라고 생각
        private long _length;
        private int _speed;

        public Conveyor(uint id, long length, int speed, string name = "") : base(id, name)
        {
            _length = length;
            _speed = speed;
        }
        public override void InitializeNode(EventCalendar evtCal)
        {
            base.InitializeNode(evtCal);
            
        }

        public override void ExternalFunction(Time simTime, SimPort port)
        {
            switch ((PortType)port.PortType) {
                case PortType.TAKEN:
                    var part = port.GetParam<Part>("part");
                    Console.WriteLine($"[{simTime, 8}] {Name}  : got Part ID #{part.GetId()}");
                    break;
            }
        }
    }
}
