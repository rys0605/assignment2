using Queueing;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace factory
{
    public class Drawing
    {

        private readonly List<Part> _eventList;
        private readonly List<Part> _createdList;
        private readonly List<Part> _srcConveyorbelt;

        public event Action<Part> SendPart;
        public event Action<Part> PutConveyor;

        public Drawing(List<Part> eventList)
        {
            _eventList = eventList;

            _createdList = new(eventList);
            _createdList.Sort((a, b) => a.GetId().CompareTo(b.GetId()));


            _srcConveyorbelt = new(eventList);
            _srcConveyorbelt.Sort((a, b) => a.GetCreatedTime().CompareTo(b.GetCreatedTime()));

        }

        internal void DrawingCreatedList(int currentTime)
        {
            if (_createdList.Count == 0) return;
            var part = _createdList[0];
            if (part.GetCreatedTime() != currentTime) return;

            SendPart?.Invoke(part);
            _createdList.RemoveAt(0);
        }

        internal void PutPartToConveyorBelt(int currentTime)
        {
            if (_srcConveyorbelt.Count == 0) return;
            var part = _srcConveyorbelt[0];

            if (part.GetCreatedTime() != currentTime) return;

            PutConveyor?.Invoke(part);
            _srcConveyorbelt.RemoveAt(0);
        }

        internal int CalcDistance(double ConveyorLength, double Speed, int UiLength)
        {
            int distancePerTick = (int)(Speed * UiLength) / (int)ConveyorLength;
            return distancePerTick;
        }
    }
}
