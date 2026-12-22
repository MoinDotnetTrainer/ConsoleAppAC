using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
public delegate void cal1();//delegate class
public delegate int cal2(int x, int y);//delegate class
namespace ConsoleAppAC
{
    public class DelegatesExample
    {
        public void m1() {
            Console.WriteLine("M1");
        }
        public void Add() 
        {
            int x = 34, y = 45, z;
            z = x + y;
            Console.WriteLine("Add is:"+z);
        }
        public void Sub() {
            int x = 34, y = 45, z;
            z = x - y;
            Console.WriteLine("Sub is:"+z);
        }
        public int Mul(int x, int y) {
            int z;
            z = x * y;
            Console.WriteLine("mul is:"+z);
            return z;
        }
        public int Div(int x, int y) {
            int z;
            z = x / y;
            Console.WriteLine("Div is:"+z);
            return z;
        }
        public int Rem(int x, int y) {
            int z;
            z = x % y;
            Console.WriteLine("rem is:"+z);
            return z;
        }
    }
}
