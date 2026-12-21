using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppAC
{
    abstract class Banking
    {
        public abstract void Withdraw();
        public abstract void Deposite();
        // has only a signature and no implementation
    }

    class SBIBank : Banking
    {
        public override void Withdraw()
        {
            Console.WriteLine("Withdraw from SBI");
        }
        public override void Deposite()
        {
            Console.WriteLine("Deposite from SBI");
        }
    }
    class AxizBank : Banking
    {
        public override void Withdraw()
        {
            Console.WriteLine("Withdraw from Axiz");
        }
        public override void Deposite()
        {
            Console.WriteLine("Deposite from axis");
        }
    }

    abstract class xyzOrg
    {
        public abstract void Salary();
    }

    class ITdept : xyzOrg
    {
        public override void Salary()
        {
            Console.WriteLine("Salary for IT dept");
        }
    }   

    class HRdept : xyzOrg
    {
        public override void Salary()
        {
            Console.WriteLine("Salary for HR dept");
        }
    }   

    abstract class Vehicle
    { 
    public abstract void Break();   
    }

    class BMWX5 : Vehicle
    {
        public override void Break()
        {
            Console.WriteLine("Breaks for BMWX5");
        }
    }   

    class BMWX7 : Vehicle
    {
        public override void Break()
        {
            Console.WriteLine("Breaks for BMWX7");
        }
    }   

}
