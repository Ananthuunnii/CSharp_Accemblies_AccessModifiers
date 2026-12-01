using System;
namespace Project_A
{
    class Class_C
    {

        // PRIVATE
        void DisplayBaseClassMembers()
        {
            Console.WriteLine("inside the individual class C Member");

            Class_A classA = new Class_A();

            //Console.WriteLine(classA.privateVar);      // Not accessible by this individual class
        }
    }
}
