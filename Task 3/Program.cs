using System;

namespace Task_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Printer printer = new Printer();
            printer.Print("Hello World");
            printer.Print(100);
            printer.Print("Repeat", 3);

            Console.WriteLine("\n Teacher Polymorphism ");


            NepaliTeacher nt = new NepaliTeacher();
            nt.Name = "Ram";
            nt.Teaching();
            nt.SalaryInfo(); // calling the sealed SalaryInfo() method, sealed method cannot be overridden

            Console.WriteLine();

            EnglishTeacher et = new EnglishTeacher();
            et.Name = "John";
            et.Teaching();
            et.SalaryInfo(); // calling the sealed SalaryInfo() method, sealed method cannot be overridden
        }
    }
}
