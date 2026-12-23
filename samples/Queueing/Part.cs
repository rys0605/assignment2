using Simulation.Engine;


namespace Queueing
{
    public class Part : SimObj
    {
        private long _id;
        private readonly Time _processingTime;
        private readonly Time _createdTime;
        public Time EquipmentArrviedTime = Time.Infinity;
        public Time EquipmentWorkEndTime = Time.Infinity;
        public Time EndTime = Time.Infinity;
        public Time EquipmentWorkStartTime = Time.Infinity;
        public Part(uint id, int processingTime, int createdTime, string name = "") : base(id, name)
        {
            _id = id;
            _createdTime = createdTime;
            _processingTime = processingTime;
        }
        public Time GetCreatedTime()
        {
            return _createdTime;
        }

        public Time GetProcessingTime()
        {
            return _processingTime;
        }
        public Time GetWaitingTime()
        {
            return EquipmentWorkEndTime - _processingTime - EquipmentArrviedTime;
        }

        public long GetId()
        {
            return _id;
        }
    }
}
