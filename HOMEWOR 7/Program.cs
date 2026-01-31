using System;
using Vehicles;

namespace App
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter car model: ");
            string model = Console.ReadLine();

           
            Car myCar = new Car(model);

            
            myCar.Accelerate(); // Speed: 10
            myCar.Accelerate(); // Speed: 20
            myCar.Brake();      // Speed: 10
        }
    }
}
