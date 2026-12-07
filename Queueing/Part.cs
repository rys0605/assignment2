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
        private long _id;
        private readonly Time _processingTime;
        private readonly Time _startTime;
        private readonly Time _endTime;
        public Part(uint id, int processingTime ,int StartTime, string name = "") : base(id, name)
        {
            _id = id;
            _startTime = StartTime;
            _processingTime = processingTime;
            _endTime = _startTime + processingTime;
        }
        public Time GetSimStartTime() {
            return _startTime;
        }

        public Time GetSimEndTime() {
            return _endTime;
        }

        public Time GetProcessingTime()
        {
            return _processingTime;
        }


        public long GetId()
        {
            return _id;
        }
    }
}
