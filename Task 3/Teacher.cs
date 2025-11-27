using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_3
{
    class Teacher
    {
        public string Name { get; set; }

        public virtual void Teaching()
        {
            Console.WriteLine("Teacher teaches in English");
        }

        // This method is sealed
        public sealed void SalaryInfo()
        {
            Console.WriteLine("Salary cannot be overridden");
        }
    }

    class NepaliTeacher : Teacher
    {
        public override void Teaching()
        {
            Console.WriteLine("Nepali Teacher teaches in Nepali");
        }
    }

    class EnglishTeacher : Teacher
    {
        // No override needed
    }
}

