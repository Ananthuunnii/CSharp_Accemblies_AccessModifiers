using System;
using Project_A;
namespace Project_B
{
    class Class_X:Class_A
    {
        void DisplayDerivedClass()
        {
            Console.WriteLine("inside the Project B inherited class X ");

            //Console.WriteLine(privatevar);      // not accessible getting error

        }
    }
}
