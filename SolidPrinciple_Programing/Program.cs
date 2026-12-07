using SolidPrinciple_Programing.Open_Closed_Principle;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidPrinciple_Programing
{
    /// <summary>
    /// Open_clode_Principle: Software entities (classes, modules, functions, etc.) should be open for extension but closed for modification.
    /// </summary>

    //class Program
    //{
    //    static void Main()
    //    {
    //        Director director = new Director();

    //        // Existing functionality
    //        director.DirectMovie();

    //        SkillExecutor executor = new SkillExecutor();

    //        // Additional functionality
    //        executor.Execute(new ProducerSkill());
    //        executor.Execute(new ScriptWriterSkill());
    //    }
    //}


    //internal class Program
    //{
    //    static void Main(string[] args)
    //    {

    //        ICameraMan cameraMan1 = new Director();

    //        ICameraMan cameraMan2 = new AssistantDirector();

    //        Producer producer1 = new Producer(cameraMan1);

    //        Producer producer2 = new Producer(cameraMan2);

    //        Console.WriteLine("First Producer:");
    //        producer1.ProducePhoto();

    //        Console.WriteLine();

    //        Console.WriteLine("Second Producer:");
    //        producer2.ProducePhoto();
    //    }
    //}

}
