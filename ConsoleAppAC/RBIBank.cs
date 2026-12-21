using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppAC
{
    class RBIBank
    {
        public virtual void Withdraw()
        {
            Console.WriteLine("Withdraw from RBI");
        }
        public virtual void Deposite()
        {
            Console.WriteLine("Deposite from RBI");
        }
    }
    class SBI :RBIBank
    {
        public new void Withdraw()
        {
            Console.WriteLine("Withdraw from SBI");
        }
        public override void Deposite()
        {
            Console.WriteLine("Deposite from SBI");
        }
    }
}
