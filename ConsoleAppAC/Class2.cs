using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppAC
{
    static class Class2
    {
        static Class2() {
            Console.WriteLine("Static constr");
        } // static constructor   

       

        public static void M1() {
            Console.WriteLine("m1");
        } // object
        public static void M2() { } //classname
    }
}
