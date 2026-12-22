using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppAC
{
    class GenEx
    {
        public void M1(int x, int y) { }

        // datatype as an argumrnt
        // <> , dont get anything

        // generics , class & methods

        // gen methods uses type as an argument , insted of datatype

        public void M2<type1,type2>(type1 x , type2 y) {
            Console.WriteLine(x);
            Console.WriteLine(y);
        }
        public void M3<type1>(type1 x ) {
            Console.WriteLine(x);
        }
    }


    class GenClass<t1>
    {
        public void M1(t1 x) { }

        public void M2(t1 x) { }
    }
}
