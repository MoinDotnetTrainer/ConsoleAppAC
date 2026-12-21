using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppAC
{
    internal class ClassSample
    {
        public ClassSample() // cons
        {
            Console.WriteLine("Constructor called");
        }
        public ClassSample(int x) // cons
        {
            Console.WriteLine("Constructor called");
        }
        public  int Add()
        {
            int x = 43, y = 3, z;
            z = x + y;
            Console.WriteLine($"Add is {z}");
            // Compilker
            return z;
        }
        public void Sub(int x, int y)
        {
            int z = x - y;
            Console.WriteLine($"Sub is {z}");
        }

        public void Mul(int x = 45, int y = 34)
        {
            int z = x * y;
            Console.WriteLine($"Mul is {z}");
        }

        public void Div(int x,params int[] y) {
            Console.WriteLine(x);
            foreach (var item in y)
            {
                Console.WriteLine(item);
            }
            
        }
    }
}
