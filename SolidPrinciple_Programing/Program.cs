using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidPrinciple_Programing
{



   

    internal class Program
    {
        static void Main(string[] args)
        {

            ICameraMan cameraMan1 = new Director();

            ICameraMan cameraMan2 = new AssistantDirector();

            Producer producer1 = new Producer(cameraMan1);

            Producer producer2 = new Producer(cameraMan2);

            Console.WriteLine("First Producer:");
            producer1.ProducePhoto();

            Console.WriteLine();

            Console.WriteLine("Second Producer:");
            producer2.ProducePhoto();
        }
    }
}
