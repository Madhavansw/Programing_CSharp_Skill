using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Programing_CSharp_Skill
{

    public sealed class SingletonPattern
    {
        // 1. Lazy initialization with thread safety
        private static readonly Lazy<SingletonPattern> _instance =
            new Lazy<SingletonPattern>(() => new SingletonPattern());

        // 2. Private constructor
        private SingletonPattern()
        {
            Console.WriteLine("Singleton object created");
        }

        // 3. Public property to access the single instance
        public static SingletonPattern Instance => _instance.Value;

        // 4. Example business method
        public void ShowMessage()
        {
            Console.WriteLine("Singleton method called");
        }
    }

}
