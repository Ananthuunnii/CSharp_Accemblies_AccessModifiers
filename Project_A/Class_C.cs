using System;
namespace Project_A
{
    class Class_C
    {

        void DisplayBaseClassMembers()
        {
            // PRIVATE
            Console.WriteLine("inside the individual class C Member");
            Class_A classA = new Class_A();

            //Console.WriteLine(classA.privateVar);      // Not accessible by this individual class


            //PROTECTED

            //Console.WriteLine(classA.protectedVar);      // Not accessible by individual class

            //PROTECTED INTERNAL
            Console.WriteLine(classA.prottdinternalVar);      // accessible by individual class in same assembly

            //PUBLIC
            Console.WriteLine(classA.publicVar);      // accessible by any class
        }
    }
}
