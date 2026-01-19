using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oopsexample_objectclassconstructorexaple
{
    internal class Program
    {
        static void Main(string[] args)
        {
            myclass objectname1 = new myclass();//it will call the default constuctor.
            myclass objectname2 = new myclass();//it will call the default constuctor.
            myclass objectname9 = new myclass(10);//it is calling single parameterized constutor
            myclass objectname10 = new myclass(10, 20);//it is calling two parameterized constutor
            myclass objectname11 = new myclass(10, 20, 10.6);//it is calling 3 parameterized constutor
            myclass objectname12 = new myclass("abc", 20, 10);//it is calling 3 parameterized constutor
            myclass objectname13 = new myclass(20, 10, "abc");//it is calling 3 parameterized constutor
        }
    }
}
/*
output:
I am parameter less constuctor
default constructor is calling...........
I am parameter less constuctor
default constructor is calling...........
I am parameterized constuctor with int a
I am parameterized constuctor with int a,int b
I am parameterized constuctor with int a, int b, double d
I am parameterized constuctor with string a, int b, int d
I am parameterized constuctor with int a, int b,string c
*/
