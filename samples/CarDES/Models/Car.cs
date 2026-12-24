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
        public Car(uint id, string name = "") : base(id, name)
        {
        }

    }
}
