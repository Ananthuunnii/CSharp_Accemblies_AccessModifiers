using System;
using Project_A;
namespace Project_B
{
    class Class_Y
    {
        void DisplayDerivedClass()
        {

            // PRIVATE
            Console.WriteLine("inside the Project B inherited class X ");
            Class_A classA = new Class_A();

            //Console.WriteLine(classA.privatevar);      // not accessible getting error


            //PROTECTED

            //Console.WriteLine(classA.protectedVar);      // Not accessible by individual class

            //INTERNAL

            //Console.WriteLine(classA.internalVar);      // Not accessible by outer project class's properties

            //PROTECTED INTERNAL
            //Console.WriteLine(classA.prottdinternalVar);      //Not accessible by outside assembly 

            //PUBLIC
            Console.WriteLine(classA.publicVar);      // accessible by any class

        }
    }
}
