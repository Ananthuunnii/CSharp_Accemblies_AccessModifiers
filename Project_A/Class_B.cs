using System;
namespace Project_A
{
    class Class_B : Class_A
    {

        // PRIVATE
        void DisplayDerivedClass()
        {
            Console.WriteLine("inside the derived class");
            //Console.WriteLine(privatevar);      // not accessible getting error
        }

    }
}
