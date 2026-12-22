using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppAC
{
    class Props
    {
        //properties
        private static int x;
        //paper 1 50 
        public static int x_
        {
            get { return x; }
            set
            {

                if (value > 50 || value < 0)
                {
                    throw new ArgumentOutOfRangeException("Value is not correct");
                }
                else
                {
                    x = value;
                }
            }
        }


        private static int y;

        //paper 2 == 50
        public static int y_
        {
            get { return y; }
            set
            {
                if (value > 50 || value < 0)
                {
                    throw new ArgumentOutOfRangeException("Value is not correct");
                }
                else
                {
                    y = value;
                }
            }
        }


        public static void add()
        {
            int z = x + y;
            Console.WriteLine("The value of z is: " + z);

        }
    }

    class p1
    {

     
        public void M1()
        {
            Props.x_ = 10;
            Props.y_ = 20;
            int z = Props.x_ + Props.y_;
            Console.WriteLine("The value of z is: " + z);
        }
    }
}
