using Simulation.Engine;
using System.Diagnostics;


namespace Queueing
{

    public class EquipmentNode : SimNode
    {
        private Queue<Part> _waiting = new();
        private Dictionary<long, Part> _working = new Dictionary<long, Part>(5);

        private int _workingSize;
        private readonly Conveyor _conveyor;
        public Action<Part> GoToWaitingQueue;
        public Action<Part> GoToWorkingQueue;
        public Action<Part> WorkingDone;
        public Action<Part> PopWaitedList;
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
        public EquipmentNode(uint id, int workingSize, Conveyor eqpConveyor, string name = "") : base(id, name)
        {
            _workingSize = workingSize;
            _conveyor = eqpConveyor;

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
                    ArgumentNullException.ThrowIfNull(DonePart);
                    DonePart.EquipmentWorkEndTime = simTime;
                    WorkingDone?.Invoke(DonePart);
                    ProcessCount++;

                    if (_waiting.Count > 0)
                    {
                        var WaitedPart = _waiting.Dequeue();
                        _working[WaitedPart.ID] = WaitedPart;
                        SimPort PartPort = new SimPort((int)PortType.CONSUME, WaitedPart, this);
                        PopWaitedList?.Invoke(WaitedPart);
                        WaitedPart.EquipmentWorkStartTime = simTime;
                        ScheduleAfter(WaitedPart.GetProcessingTime(), PartPort);
                        Console.WriteLine($"[PUSH FROM WAITING QUEUE] push the Part Id {WaitedPart.GetId()} and Put Working List WorkingListCount : {_working.Count}");
                    }

                    SendTo(_conveyor, new SimPort((int)EquipmentNode.PortType.TAKEN).With("part", DonePart));
                    //conveyor로 보내짐
                    Console.WriteLine($"[WORKING DONE] [{simTime,8}] part id : {DonePart.GetId()}  SentTime : {DonePart.GetCreatedTime()}  EndTime : {DonePart.EquipmentWorkEndTime}  WaitingTime : {DonePart.GetWaitingTime()} | processingTime {DonePart.GetProcessingTime()}|   CurrentWorkingQueueCount : {_working.Count}");
                    break;
            }
        }
        public override void ExternalFunction(Time simTime, SimPort port)
        {
            switch ((PortType)port.PortType)
            {
                case PortType.TAKEN:
                    var part = port.GetParam<Part>("part");;
                    part.EquipmentArrviedTime = simTime;
                    if (_working.Count >= _workingSize)
                    {
                        _waiting.Enqueue(part);
                        GoToWaitingQueue?.Invoke(part);
                        Console.WriteLine($"WARNING!!! FULLL[{simTime,8}] {Name} The Queue is full!! push the Waiting Queue part# {part.GetId()} And WaitingQueue Size : {_waiting.Count}");
                        return;
                    }
                    SimPort PartPort = new SimPort((int)PortType.CONSUME, part, this);
                    part.EquipmentWorkStartTime = simTime;
                    ScheduleAfter(part.GetProcessingTime(), PartPort);
                    _working[part.ID] = part;
                    GoToWorkingQueue?.Invoke(part);
                    Console.WriteLine($"=========[{simTime,8}] {Name}   <Conveyor Moving DONE>: got Part ID #{part.GetId()}");
                    break;
            }
        }
    }
}
