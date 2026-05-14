using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2._05._2026
{
    public class Trolleybus : PublicTransport
    {
        private double batteryCapacity;

        public Trolleybus(string number, int capacity, double currentSpeed, double batteryCapacity)
            : base(number, capacity, currentSpeed)
        {
            this.batteryCapacity = batteryCapacity;
        }

        public override string GetInfo()
        {
            return base.GetInfo() + $", Ёмкость аккумулятора: {batteryCapacity} кВт·ч";
        }

        public double CalculateMaxDistance()
        {
            // расход: 200 кВт на 70 км
            return (batteryCapacity * 70) / 200;
        }
    }
}
