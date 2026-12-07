using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidPrinciple_Programing.Open_Closed_Principle
{
    ///summary>
    ///Remember this interview definition
    /// <summary>
    /// summary>
    /// </summary>sed Principle: A class should be open for extension but closed for modification.
    ///The important distinction is that adding new functionality should not require changing the existing, tested implementation.
    ///summary>


    /// <summary>
    /// Understand the difference
    ///Approach Purpose
    ///Partial class Split one class across multiple files
    ///Extension method    Add external methods to an existing type
    ///Interface + polymorphism Support extensible implementations
    /// </summary>
    public class Director
    {
        public void TakePhoto()
        {
            Console.WriteLine("Director is taking a photo.");
        }
        public void DirectMovie()
        {            
            Console.WriteLine("Director is directing a movie.");
        }  
        public void WriteScript()
        {
            Console.WriteLine("Director is writing a script.");
        }
    }
    /// <summary>
    /// file name : DirectorExtensions.cs
    /// </summary>
    public partial class DirectorOpCL
    {
        public void WriteDialogues()
        {
            Console.WriteLine("Director is editing a movie.");
        }

    }
    /// <summary>
    ///  extension method to add new functionality to the Director class without modifying it.
    /// </summary>

    public static class DirectorExtentions
    {
        public  static void EditMovie( this Director _director)
        {
            Console.WriteLine("Director is editing a movie.");
        }
    }
    ///<summary>
    ///this is for the Open Closed Principle: using runtime polymorphism to add new functionality to the Director class without modifying it.
    ///</summary>
    ///

    public interface IMovieSkill
    {
        void PerformSkill();
    }

    public class ProducerSkill : IMovieSkill
    {
        public void PerformSkill()
        {
            Console.WriteLine("Producing a movie");
        }
    }

    public class ScriptWriterSkill : IMovieSkill
    {
        public void PerformSkill()
        {
            Console.WriteLine("Writing a movie script");
        }
    }

    public class SkillExecutor
    {
        public void Execute(IMovieSkill skill)
        {
            skill.PerformSkill();
        }
    }

    /// <summary>
    /// This is main method to demonstrate the Open Closed Principle using runtime polymorphism.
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


}
