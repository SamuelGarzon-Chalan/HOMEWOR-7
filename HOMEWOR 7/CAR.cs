using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vehicles
{
    class Car
    {

        private string model;
        private int speed;


        public Car(string model)
        {
            this.model = model;
            speed = 0;
        }

        public void Accelerate()
        {
            speed += 10;
            Console.WriteLine($"Speed: {speed}");
        }

        public void Brake()
        {
            speed -= 10;
            Console.WriteLine($"Speed: {speed}");
        }
    }
}
