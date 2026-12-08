using Simulation.Engine;


namespace Queueing
{
    public class Part : SimObj
    {
        private long _id;
        private readonly Time _processingTime;
        private readonly Time _sentTime;
        public Time ConveyorArrivedTime;
        public Time EquipmentArrviedTime;
        public Time EquipmentWorkEndTime { get; set; } = Time.Infinity;
        private Time WaitingTime;
        public Part(uint id, int processingTime ,int StartTime, string name = "") : base(id, name)
        {
            _id = id;
            _sentTime = StartTime;
            _processingTime = processingTime;
        }
        public Time GetSentTime() {
            return _sentTime;
        }

        public Time GetProcessingTime()
        {
            return _processingTime;
        }
        public Time GetWaitingTime() { 
            return EquipmentWorkEndTime - _processingTime - EquipmentArrviedTime;
        }

        public long GetId()
        {
            return _id;
        }
    }
}
