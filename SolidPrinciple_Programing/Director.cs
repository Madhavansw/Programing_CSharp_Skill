namespace SolidPrinciple_Programing
{



    using System;

    // STEP 2: First implementation
    public sealed class Director : ICameraMan
    {
        public void TakePhoto()
        {
            Console.WriteLine("Director is taking a photo.");
        }
    }
}
