using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidPrinciple_Programing.Interface_Segregation_Principle
{
    public interface IDirector
    {
        void DirectMovie();
        void ProduceMovie();
        void WriteScript();
    }

    /// <summary>
    /// This is a design problem because the class is forced to implement
    /// methods it doesn't need.
    /// </summary>
    public class AssistantDirector : IDirector
    {
        public void DirectMovie()
        {
            Console.WriteLine("Assistant Director is directing.");
        }

        public void ProduceMovie()
        {
            throw new NotImplementedException();
        }

        public void WriteScript()
        {
            throw new NotImplementedException();
        }
    }
    /// <summary> 
    /// With ISP (Good example)
    ///Split the large interface into smaller interfaces.
    ///</summary>  
    ///

    public interface IDirecting
    {
        void DirectMovie();
    }

    public interface IProducing
    {
        void ProduceMovie();
    }

    public interface IScriptWriting
    {
        void WriteScript();
    }

    /// <summary> 
    /// Now each class implements only the interfaces it needs.
    /// </summary>
    /// 

    public class Director : IDirecting
    {
        public void DirectMovie()
        {
            Console.WriteLine("Director is directing a movie.");
        }
    }

    public class Producer : IProducing
    {
        public void ProduceMovie()
        {
            Console.WriteLine("Producer is producing a movie.");
        }
    }

    public class ScriptWriter : IScriptWriting
    {
        public void WriteScript()
        {
            Console.WriteLine("Script Writer is writing a script.");
        }
    }

}
