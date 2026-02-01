using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laba3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Car car = new Car();
            car.Print();

            Car car1 = new Car("Renault");
            car1.Print();

            Car car2 = new Car("Pego", "X3", 1000000);
            car2.Print();

            Car car3 = new Car(car);
            car3.Print();

            Diler diler = new Diler();
            diler.Print();

            Diler diler1 = new Diler("Motor");
            diler1.Print();

            Diler diler2 = new Diler("LadaMotors", "Nekrasova 26", "+79995184405");
            diler2.Print();

            Diler diler3 = new Diler(diler);
            diler3.Print();

            Console.ReadKey();
        }
    }
}
