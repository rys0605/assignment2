using Simulation.Engine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarDES.Models
{
    internal class Car : SimObj
    {
        private readonly int _length = 800;
        private readonly int _speed = 1500;
        private readonly OhtRailLineStation _startPoint;
        private readonly OhtRailLineStation _endPoint;
        public Car(uint id, OhtRailLineStation startPoint, OhtRailLineStation endPoint, string name = "") : base(id, name)
        {
            _startPoint = startPoint;
            _endPoint = endPoint;
        }

        public override string ToString() => $"ID : {base.ID},  startPoint: {_startPoint.GetFullId()}, endPoint: ({_endPoint.GetFullId()})";
    }
}
