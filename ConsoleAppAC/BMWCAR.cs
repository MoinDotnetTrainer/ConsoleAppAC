using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppAC
{
    internal class BMWCAR
    {
        public  virtual void Break() {
            Console.WriteLine("Breaks for BMW");
        }
    }

    //class BMWX5 : BMWCAR
    //{
    //    public override void Break()
    //    {
    //        Console.WriteLine("Breaks for BMWX5");
    //    }
    //}
}
