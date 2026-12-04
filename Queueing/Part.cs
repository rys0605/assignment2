using Simulation.Engine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Queueing
{
    public class Part : SimObj
    {
        private uint _id;
        private readonly Time _processingTime;
        private readonly Time _startTime;
        public int endTime = 0;
        public Part(uint id, int processingTime ,int StartTime, string name = "") : base(id, name)
        {
            _id = id;
            _startTime = StartTime;
            _processingTime = processingTime;
        }
        public Time GetStartTime() {
            return _startTime;
        }

        public Time GetProcessingTime()
        {
            return _processingTime;
        }


        public uint GetId()
        {
            return _id;
        }
    }
}
