using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oopsexample_objectclassconstructorexaple
{
    internal class myclass
    {
        //Constructor overloading
        //here parameters are diffrent in constuctor..
        public myclass()//parameter less constructor or user defined default constuctor
        {
            Console.WriteLine("I am parameter less constuctor");
            Console.WriteLine("default constructor is calling...........");
        }
        public myclass(int a)//single parameterized constuctor.
        {
            Console.WriteLine("I am parameterized constuctor with int a");
         
        }
        public myclass(int a,int b)//2 parameterized constuctor.
        {
            Console.WriteLine("I am parameterized constuctor with int a,int b");
           
        }
        public myclass(int a, int b,string c)//3 parameterized constuctor with diffrent parameters.
        {
            Console.WriteLine("I am parameterized constuctor with int a, int b,string c");
           
        }
        public myclass(int a, int b, double d)//3 parameterized constuctor with diffrent parameters.
        {
            Console.WriteLine("I am parameterized constuctor with int a, int b, double d");

        }
        //note:if you create any constuctor same combination should not be repeat.if you repeat same combination it will throw compile time error.
        public myclass(string a, int b, int d)//3 parameterized constuctor with diffrent parameters.
        {
            Console.WriteLine("I am parameterized constuctor with string a, int b, int d");
        }
    }
}
