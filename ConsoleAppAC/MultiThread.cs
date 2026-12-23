using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppAC
{
    class MultiThread
    {
        public void M1()
        {
            for (int i = 0; i < 10; i++)
            {
                if (i == 5)
                {
                    Thread.Sleep(4000); // hold or sleep , waiting
                }
                Console.WriteLine("Task 1:" + i);
            }
        }
        public void M2()
        {
            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine("Task 2:" + i);
            }
        }
    }


    public class MultiTask2
    {
        public static async void Exe()
        {
            Task t1 = Task.Run(() => MultiTask2.Method1());

            Task t2 = Task.Run(() => MultiTask2.Method2());

            await Task.WhenAll(t1, t2);

            Console.WriteLine("All tasks completed");
        }
        public static void Method1()
        {
            for (int i = 1; i <= 5; i++)
            {
                if (i==5)
                {
                    Thread.Sleep(4000);
                }
                Console.WriteLine("Task 1: " + i);
            }
        }

        public static void Method2()
        {
            for (int i = 1; i <= 5; i++)
            {
                Console.WriteLine("Task 2: " + i);
            }
        }
    }
}
