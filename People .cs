using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2._05._2026
{

    public class People
    {
        
        private string name;
        private int age;

        // Конструктор
        public People(string name, int age)
        {
            this.name = name;
            this.age = age;
        }

       
        public virtual string GetInfo()
        {
            return $"Имя: {name}, Возраст: {age}";
        }

    }
}