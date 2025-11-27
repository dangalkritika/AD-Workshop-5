using System;
using System.Runtime.ConstrainedExecution;

namespace Task_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Car car = new Car();
            car.Brand = "Toyota";
            car.Speed = 120;
            car.Seats = 5;

            Motorcycle bike = new Motorcycle();
            bike.Brand = "Yamaha";
            bike.Speed = 80;
            bike.Type = "Sport";

            car.Start();
            car.DisplayInfo();
            car.Stop();

            Console.WriteLine();

            bike.Start();
            bike.DisplayInfo();
            bike.Stop();
        }
    }
}
