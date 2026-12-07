using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidPrinciple_Programing.Liskov_Substitution_Principle
{
    public class Director
    {
        public virtual void DoDirectMovie()
        {
            Console.WriteLine("Director is directing a movie.");
        }
    }

    public class AssistantDirector : Director
    {
        public override void DoDirectMovie()
        {
            Console.WriteLine("Assistant Director is assisting in directing a movie.");
        }
    }

    public class DirectService
    {
        public void ExecuteDirectService(Director director)
        {
            director.DoDirectMovie();
        }
    }

    //class Program
    //{
    //    static void Main()
    //    {
    //        DirectService service = new DirectService();

    //        Director director = new Director();
    //        AssistantDirector assistant = new AssistantDirector();

    //        service.ExecuteDirectService(director);
    //        service.ExecuteDirectService(assistant);
    //    }
    //}



}
