using System;
namespace Project_A
{
    public class Class_A
    {

        // PRIVATE
        private string privateVar = "I am a sucessfull person am try    ing to achive my dreams and goals";


        void DisplayBaseClassMembers()
        {
            Console.WriteLine("inside the Base class Member");
            Console.WriteLine(privateVar);      // accessible by Basce class
        }
    }
}
