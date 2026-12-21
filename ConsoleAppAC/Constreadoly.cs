using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppAC
{
    class Constreadoly
    {
        // variables
        int x;
        const int y =89;
        readonly int z;

        public Constreadoly(int x)
        {
            this.x = x;
            //y = 45;
            z = 32;
        }
        public void M1()
        {
            x = 45;
          //  y = 45;
           // z = 34;
        }

    }
}
