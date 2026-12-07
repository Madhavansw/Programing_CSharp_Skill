using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidPrinciple_Programing.Dependency_Inversion_Principle
{
    /// <summary>
    /// High-level classes should not depend directly on low-level classes. 
    /// Both should depend on abstractions (interfaces).
    ///</summary>
    public class Director
    {
        public void DirectMovie()
        {
            Console.WriteLine("Director is directing a movie.");
        }
    }

    public class Producer
    {
        private Director _director;

        public Producer()
        {
            _director = new Director();
        }

        public void ProduceMovie()
        {
            _director.DirectMovie();
        }
    }

    /// <summary>
    /// Problem: Producer directly depends on the concrete Director class.
    /// </summary>
    /// 

    ///<summary
    ///With DIP (Loosely coupled)
    ///</summary>
    ///
    public interface IDirector
    {
        void DirectMovie();
    }
    public class DirectorDIP : IDirector
    {
        public void DirectMovie()
        {
            Console.WriteLine("Director is directing a movie.");
        }
    }

    public class AssistantDirectorDIP : IDirector
    {
        public void DirectMovie()
        {
            Console.WriteLine("Assistant Director is directing a movie.");
        }
    }

    public class ProducerDIP
    {
        private readonly IDirector _director;

        public ProducerDIP(IDirector director)
        {
            _director = director;
        }

        public void ProduceMovie()
        {
            _director.DirectMovie();
        }
    }
    /// <summary>
    /// Create objects and inject dependencies
    /// </summary>

    //class Program
    //{
    //    static void Main()
    //    {
    //        // Inject Director
    //        ProducerDIP producer1 = new ProducerDIP(new DirectorDIP());

    //        // Inject AssistantDirector
    //        ProducerDIP producer2 = new ProducerDIP(new AssistantDirectorDIP());

    //        Console.WriteLine("First Producer:");
    //        producer1.ProduceMovie();

    //        Console.WriteLine();

    //        Console.WriteLine("Second Producer:");
    //        producer2.ProduceMovie();
    //    }
    //}

}
