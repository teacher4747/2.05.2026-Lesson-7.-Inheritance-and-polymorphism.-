using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace _2._05._2026
{
    public class PublicTransport
    {
        protected string number;
        protected int capacity;
        protected double currentSpeed;

        public PublicTransport(string number, int capacity, double currentSpeed)
        {
            this.number = number;
            this.capacity = capacity;
            this.currentSpeed = currentSpeed;
        }

        public virtual string GetInfo()
        {
            return $"Номер: {number}, Вместимость: {capacity}, Скорость: {currentSpeed} км/ч";
        }
    }
}