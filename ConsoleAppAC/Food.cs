using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppAC
{
    internal class Food
    {
        public virtual void HumansFood() {
            Console.WriteLine("Food for Human");
        }
    }

    class Dogs : Food
    {
        public override void HumansFood()
        {
            Console.WriteLine("Food for Dogs");
        }
    }
}
