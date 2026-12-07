using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidPrinciple_Programing.Single_Responsibility_Principle__SRP
{
    internal class Director
    {
        public void TakePhoto()
        {
            Console.WriteLine("Director is taking a photo.");
        }
        public void DirectMovie()
        {            
            
          Console.WriteLine("Director is directing a movie.");

        }
       public void EditMovie()
        {
            Console.WriteLine("Director is editing a movie.");
        }
        public void WriteScript()
        {
            Console.WriteLine("Director is writing a script.");
        }
    }

    /// <summary>
    /// Single Responsibility Principle: A class can have multiple methods,
    /// but it should have only one responsibility and one reason to change.
    /// </summary>
    internal class DirectorSPR
    {
        public void DirectMovie()
        {
            Console.WriteLine("Director is directing a movie.");
        }
    }

    internal class Photographer
    {
        public void TakePhoto()
        {
            Console.WriteLine("Photographer is taking a photo.");
        }
    }

    internal class MovieEditor
    {
        public void EditMovie()
        {
            Console.WriteLine("Editor is editing a movie.");
        }
    }

    internal class ScriptWriter
    {
        public void WriteScript()
        {
            Console.WriteLine("Writer is writing a script.");
        }
    }
}
