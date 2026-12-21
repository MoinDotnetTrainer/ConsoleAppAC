using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppAC
{
    class ConstrChain
    {
        public ConstrChain() : this(21) // default constructor
        {
            Console.WriteLine("Default constructor");
        }
        public ConstrChain(int x) : this("Hi")  // parameterized constructor
        {
            Console.WriteLine($"Parameterized constructor with value {x}");
        }
        public ConstrChain(string x)  // parameterized constructor
        {
            Console.WriteLine($"Parameterized constructor with value {x}");
        }
    }

    class ChildConstrChain : ConstrChain
    {
        public ChildConstrChain() : base()  // calling base class constructor
        {
            Console.WriteLine("Child constructor");
        }
    }
}
