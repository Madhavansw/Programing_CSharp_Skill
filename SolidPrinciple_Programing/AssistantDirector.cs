namespace SolidPrinciple_Programing
{



    using System;

    // STEP 3: Second implementation
    public sealed class AssistantDirector : ICameraMan
    {
        public void TakePhoto()
        {
            Console.WriteLine("Assistant Director is taking a photo.");
        }
    }
}
