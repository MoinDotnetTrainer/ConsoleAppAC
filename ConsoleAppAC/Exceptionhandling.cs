using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppAC
{
    class Exceptionhandling
    {
        // 2 typesof error 
        // compile time error --> syntax error
        // run time error    --> unexce at runtime

        public void Div() {
        start:
            try
            {
                Console.WriteLine("Enter x:");
                int x = Convert.ToInt32(Console.ReadLine()); //
                Console.WriteLine("Enyter y:");
                int y = Convert.ToInt32(Console.ReadLine()); //
                int z = x / y; //
                Console.WriteLine(z);

                int[] arr = { 12};
                Console.WriteLine(arr[0]); //index

                string str = null;
                Console.WriteLine(str.Length); // null ref
            }
            catch (FormatException e)
            {
                Console.WriteLine("Plz chk" + e.Message);
                goto start;
            }
            catch (DivideByZeroException e)
            {
                Console.WriteLine("Plz chk" + e.Message);
                goto start;
            }
            catch (IndexOutOfRangeException e)
            {
                Console.WriteLine("Plz chk" + e.Message);
                goto start;
            }
            catch (NullReferenceException e)
            {
                Console.WriteLine("Plz chk" + e.Message);
                goto start;
            }
        
        }


    }
}
