using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppAC
{
    class RefoutKeywords
    {
        public void m1(ref int x)
        {  // x = 10 
            Console.WriteLine($"x value {x}"); // 10
            x = x + 10; // x is 20
            Console.WriteLine($"X value after Modi {x}"); // 20
        }


        // call by value
        //call by ref  (address)
        public void Exe()
        {
            int y = 10;
            Console.WriteLine($"y is {y}"); // 10
            m1(ref y);
            Console.WriteLine($" y after  {y}"); // 20

            // y is 1010
            // x is 1234 --> 1010
        }


        // return type 

        public void M3()
        {
            Console.WriteLine("method with no return value");
        }
        public int M4()
        {
            Console.WriteLine("method with 1 int return value");
            return 1;
        }
        public (int, string) M5()
        {
            Console.WriteLine("method with 2  return value");
            return (1, "HI");
        }


        //return multiple value using out keyout
        public void Cali(int x, int y, out int add, out int sub)
        {
            add = x + y;
            sub = x - y;
        }


        public void Test()
        {
            string name = null;
            bool res = int.TryParse(name, out int result); // null reference exception
            if (res)
            {
                Console.WriteLine(name);
            }
            else
            {
                Console.WriteLine(result + "" + res);
            }
            //   Console.WriteLine(res);
        }

        // ref out
        // this base
        // virtual abstrct
    }
}
