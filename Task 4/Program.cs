using System;

namespace Task_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Car car = new Car();
            car.Display();
            car.StartEngine();
            car.StopEngine();

            Console.WriteLine();

            Bike bike = new Bike();
            bike.Display();
            bike.StartEngine();
            bike.StopEngine();
        }
    }
}
