using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace _2._05._2026
{
    public class Bus : PublicTransport
    {
        private double fuelTankCapacity;

        public Bus(string number, int capacity, double currentSpeed, double fuelTankCapacity)
            : base(number, capacity, currentSpeed)
        {
            this.fuelTankCapacity = fuelTankCapacity;
        }

        public override string GetInfo()
        {
            return base.GetInfo() + $", Вместимость бака: {fuelTankCapacity} л";
        }

        public double CalculateMaxDistance()
        {
            // расход: 20 л на 25 км
            return (fuelTankCapacity * 25) / 20;
        }
    }
}