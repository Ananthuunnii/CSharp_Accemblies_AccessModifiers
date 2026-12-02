using System;
namespace Project_A
{
    public class Class_A
    {

        // PRIVATE
        private string privateVar = "Private : only accessible within the class";

        //PROTECTED
        protected string protectedVar = "Protected : accessible in the derived class";

        //INTERNAL
        internal string internalVar = "Internal : accessible in the same assembly";
        //PROTECTED INTERNAL
        protected internal string prottdinternalVar = "protected internal : accessible in the same assembly and Derived class";

        //PUBLIC
        public string publicVar = "public : accessible anywhere within class, project, even external";



        void DisplayBaseClassMembers()
        {

            // PRIVATE
            Console.WriteLine("inside the Base class Member");
            Console.WriteLine(privateVar);      // accessible by Base class

            //PROTECTED
            Console.WriteLine(protectedVar);      // accessible by Base class

            //INTERNAL
            Console.WriteLine(internalVar);      // accessible by Base class

            //PROTECTED INTERNAL
            Console.WriteLine(prottdinternalVar);      // accessible by Base class

            //PUBLIC
            Console.WriteLine(publicVar);      // accessible by any class


        }
    }
}
