using System;
namespace Project_A
{
    class Class_B : Class_A
    {

        void DisplayDerivedClass()
        {
            
            // PRIVATE

            Console.WriteLine("inside the derived class");
            //Console.WriteLine(privatevar);      // not accessible getting error


            //PROTECTED

            Console.WriteLine(protectedVar);      // accessible by derived class

            //INTERNAL

            Console.WriteLine(internalVar);      // accessible by derived class

            //PROTECTED INTERNAL
            Console.WriteLine(prottdinternalVar);      // accessible by derived class

            //PUBLIC
            Console.WriteLine(publicVar);      // accessible by any class
        }

    }
}
