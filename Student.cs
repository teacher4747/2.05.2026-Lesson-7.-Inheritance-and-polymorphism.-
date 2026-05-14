using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace _2._05._2026
{
    public class Student : People
    {
        private int course;
        private int groupNumber;

        public Student(string name, int age, int course, int groupNumber)
            : base(name, age)
        {
            this.course = course;
            this.groupNumber = groupNumber;
        }

        public override string GetInfo()
        {
            return base.GetInfo() + $", Курс: {course}, Группа: {groupNumber}";
        }
    }
}
