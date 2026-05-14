using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace _2._05._2026
{
    public class Teacher : People
    {
        private int experienceYears;
        private int qualificationLevel; // 1 – Кандидат, 2 – Доктор

        public Teacher(string name, int age, int experienceYears, int qualificationLevel)
            : base(name, age)
        {
            this.experienceYears = experienceYears;
            this.qualificationLevel = qualificationLevel;
        }

        public override string GetInfo()
        {
            string qual = (qualificationLevel == 1) ? "Кандидат наук" : "Доктор наук";
            return base.GetInfo() + $", Стаж: {experienceYears} лет, Квалификация: {qual}";
        }

        public double CalculateSalary()
        {
            const double minWage = 16242;
            return minWage + (experienceYears * 500) + (qualificationLevel * 900);
        }
    }
}
