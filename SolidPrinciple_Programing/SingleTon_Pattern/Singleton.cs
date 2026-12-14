using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidPrinciple_Programing.SingleTon_Pattern
{
    public sealed class Singleton
    {

        /// <summary>
        /// Gets the single instance of the <see cref="Singleton"/> class.
        /// </summary>
        public static Singleton Instance { get; } = new Singleton();

        /// <summary>
        /// Explicit static constructor, so the instance is not created
        /// before the class is first used.
        /// </summary>
        static Singleton() { }

        /// <summary>
        /// Initializes a new instance of the <see cref="Singleton"/> class.
        /// </summary>
        /// <remarks>
        /// Private to ensure that only one instance can exist.
        /// </remarks>
        private Singleton() { }






    }

    
}
