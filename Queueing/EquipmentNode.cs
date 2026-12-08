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
        private Dictionary<long, Part> _working = new Dictionary<long, Part>(5);
        //private PriorityQueue<Part, (double Time, long id)> _working = new();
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
            ArgumentNullException.ThrowIfNull(port);
            switch ((PortType)port.PortType)
            {
                case PortType.CONSUME:
                    var eventPart = port.Object;
                    _working.Remove(eventPart!.ID, out var DonePart);
                    if (DonePart is null) {
                        Console.WriteLine("Done Part is null why?");
                        return;
                    }
                    DonePart.EndTime = simTime;
                    ProcessCount++;

                    if (_waiting.Count > 0)
                    {
                        var WaitedPart = _waiting.Dequeue();

                        _working[WaitedPart.ID] = WaitedPart;
                        SimPort PartPort = new SimPort((int)PortType.CONSUME, WaitedPart, this);
                        ScheduleAfter(WaitedPart.GetProcessingTime(), PartPort);
                        Console.WriteLine($"[PUSH FROM WAITING QUEUE] push the Part Id {WaitedPart.GetId()} and Put Working List WorkingListCount : {_working.Count}");
                    }

                    Console.WriteLine($"[WORKING DONE] [{simTime,8}] part id : {DonePart.GetId()}  SentTime : {DonePart.GetSentTime()}  EndTime : {DonePart.EndTime}  WaitingTime : {DonePart.GetWaitingTime()} | processingTime {DonePart.GetProcessingTime()}|   CurrentWorkingQueueCount : {_working.Count}");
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

                    SimPort PartPort = new SimPort((int)PortType.CONSUME, part, this);
                    ScheduleAfter(part.GetProcessingTime(), PartPort);

                    _working[part.ID] = part;
                    Console.WriteLine($"=========[{simTime,8}] {Name}   <Data got from srcConveyor>: got Part ID #{part.GetId()}");
                    break;
            }
        }
    }
}
