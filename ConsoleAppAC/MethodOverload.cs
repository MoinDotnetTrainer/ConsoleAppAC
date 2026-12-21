using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppAC
{
     class MethodOverload
    {
        public void M1() { }
        public int M1(int a) {
            return a;
        }
        public void M1(string a) { }
        public void M1(int a, string b) { }
    }
}
