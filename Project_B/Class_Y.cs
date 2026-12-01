using System;
using Project_A;
namespace Project_B
{
    class Class_Y
    {
        void DisplayDerivedClass()
        {
            Console.WriteLine("inside the Project B inherited class X ");

            Class_Y classy = new Class_Y();
            //Console.WriteLine(classy.privatevar);      // not accessible getting error
        }
    }
}
