using Simulation.Engine;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Queueing
{

    public class EquipmentNode : SimNode
    {
        private Queue<Part> _waiting = new();
        private PriorityQueue<Part, (double Time, long id)> _working = new();
        private int _workingSize;
        public enum PortType
        {
            TAKEN = 0,
            CONSUME = 1,
        }

        public int ProcessCount = 0;
        public EquipmentNode(uint id, int workingSize, string name = "") : base(id, name)
        {
            _workingSize = workingSize;
        }

        public override void InitializeNode(EventCalendar evtCal)
        {
            base.InitializeNode(evtCal);
            _waiting.Clear();
            _working.Clear();
            ProcessCount = 0;
        }

        public override void InternalFunction(Time simTime, SimPort port)
        {
            switch ((PortType)port.PortType)
            {
                case PortType.CONSUME:
                    var DonePart = _working.Dequeue();
                    ProcessCount++;
                    Console.WriteLine($"[WORKING DONE] [{simTime,8}] part id : {DonePart.GetId()}  StartTime : {DonePart.GetSimStartTime()}  EndTime : {DonePart.GetSimEndTime()} CurrentWorkingQueueCount : {_working.Count}");

                    if (_waiting.Count > 0)
                    {
                        while (true)
                        {
                            var WaitedPart = _waiting.Dequeue();

                            _working.Enqueue(WaitedPart, ((double Time, long id))(WaitedPart.GetSimEndTime(), WaitedPart.GetId()));
                            ScheduleAfter(WaitedPart.GetProcessingTime(), (int)PortType.CONSUME);
                            Console.WriteLine($"[POP FROM WAITING QUEUE] push the Part Id {WaitedPart.GetId()} and Put Working List WorkingListCount : {_working.Count}");

                            if (_working.Count >= _workingSize || _waiting.Count == 0) break;
                        }
                    }
                    break;

            }

        }
        public override void ExternalFunction(Time simTime, SimPort port)
        {
            switch ((PortType)port.PortType)
            {
                case PortType.TAKEN:
                    var part = port.GetParam<Part>("part");
                    if (_working.Count >= _workingSize)
                    {
                        _waiting.Enqueue(part);
                        Console.WriteLine($"WARNING!!! FULLL[{simTime,8}] {Name} The Queue is full!! push the Waiting Queue part# {part.GetId()} And WaitingQueue Size : {_waiting.Count}");
                        return;
                    }

                    _working.Enqueue(part, ((double Time, long id))(part.GetSimEndTime(), part.GetId()));
                    ScheduleAfter(part.GetProcessingTime(), (int)PortType.CONSUME);
                    Console.WriteLine($"Push the Taken Part:  {part.GetId()} WorkingCount  : {_working.Count}");
                    break;
            }

            //Console.WriteLine($"[{simTime,8}] {Name} Taken Part ID {part.GetId()} , processingTime : {part.GetProcessingTime()} part start  Time : {part.GetSimStartTime()} partSimEndTime : {part.GetSimEndTime()} current Working Queue {_working.Count}");
            
        }
    }
}
