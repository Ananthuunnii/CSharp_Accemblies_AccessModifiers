using System;
using Project_A;
namespace Project_B
{
    class Class_X:Class_A
    {
        void DisplayDerivedClass()
        {
            // PRIVATE

            Console.WriteLine("inside the Project B inherited class X ");
            //Console.WriteLine(privatevar);      // not accessible getting error


            //PROTECTED
            Console.WriteLine(protectedVar);      // accessible by derived class

            //INTERNAL
            //Console.WriteLine(internalVar);      // Not accessible by outer project class's properties

            //PROTECTED INTERNAL
            Console.WriteLine(prottdinternalVar);      // accessible by derived class

            //PUBLIC
            Console.WriteLine(publicVar);      // accessible by any class
        }
    }
}
