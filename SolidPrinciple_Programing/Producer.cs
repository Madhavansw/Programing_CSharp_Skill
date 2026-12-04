namespace SolidPrinciple_Programing
{



    using System;

    // STEP 4: Producer depends on interface, not concrete classes
    public sealed class Producer
    {
        private readonly ICameraMan _cameraMan;

        // Constructor Injection
        public Producer(ICameraMan cameraMan)
        {
            _cameraMan = cameraMan
                ?? throw new ArgumentNullException(nameof(cameraMan));
        }

        public void ProducePhoto()
        {
            Console.WriteLine("Producer is producing a photo.");

            _cameraMan.TakePhoto();
        }
    }
}
