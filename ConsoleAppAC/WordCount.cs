using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppAC
{
    public class WordCount
    {
        public int ReadFile(string filename)
        {
            int len = 0;
            using (StreamReader reader = new StreamReader(filename))
            {
                // Task.Delay(5000);
                string words = reader.ReadToEnd(); // hi hello

                len = words.Length; // 2
                Task.Delay(5000).Wait();

            }

            return len;

            // hi hello 
        }

        public void Exe()
        {
            string filename = "C:\\Users\\ADMIN\\OneDrive\\Desktop\\Redis Commands.txt";
            int result = ReadFile(filename);
            // 2
            Console.WriteLine("task1");
            Console.WriteLine("task2");
            Console.WriteLine("task3");
            Console.WriteLine("file len :" + result); // 5 Sec
            Console.WriteLine("task4");
            Console.WriteLine("task5");
            Console.WriteLine("task6");
        }

        public async Task<int> ReadFile1(string filename)
        {
            int len = 0;
            using (StreamReader reader = new StreamReader(filename))
            {
                // Task.Delay(5000);
                string words = await reader.ReadToEndAsync(); // hi hello // await 

                len = words.Length; // 2
                Task.Delay(5000).Wait();

            }

            return len;

            // hi hello 
        }

        public async void Exe1()
        {
            string filename = "C:\\Users\\ADMIN\\OneDrive\\Desktop\\Redis Commands.txt";
            Task<int> result = ReadFile1(filename);
            
            // 2
            Console.WriteLine("task1");
            Console.WriteLine("task2");
            Console.WriteLine("task3");
            int final = await result;
            Console.WriteLine("file len :" + final); // 5 Sec
            Console.WriteLine("task4");
            Console.WriteLine("task5");
            Console.WriteLine("task6");
        }
    }
}
