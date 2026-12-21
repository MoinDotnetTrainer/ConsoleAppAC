using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppAC
{

    // astrct class --> interface
     interface Interface1
    {
        void add();
    }
     interface Interface2
    {
        void Sub();
    }

    class Classtest : Interface1,Interface2
    {
        public void add()
        {
            Console.WriteLine("Add method implementation");
        }
        public void Sub()
        {
            Console.WriteLine("Sub method implementation");
        }
    }   
}
