using System.Net.Http.Headers;

namespace ConsoleAppAC
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*Console.WriteLine("Hello, World!");

            ClassSample s = new ClassSample();
            int res = s.Add();
            if (res == 43)
            {
                Console.WriteLine("do this");
            }
            else {
                Console.WriteLine("do that");
            }
                //   s.Sub(42,5);
                s.Sub(y: 234, x: 34);
            s.Mul();
            s.Div(3, 43, 345, 45);
            s.Div(23);
            */

            //  Class2.M1();


            // Constreadoly constreadoly = new Constreadoly(34);
            // constreadoly.M1();
            //  constreadoly.M1();

            //  Parent p = new Parent();
            //  p.Add();
            //   p.Sub();

            //  Child c = new Child();
            //  c.Mul();
            // c.Add();
            //     c.Sub();
            //  c.Div();


            // ConstrChain c = new ConstrChain();
            //  ChildConstrChain c1 = new ChildConstrChain();

            RBIBank r = new RBIBank();
            r.Withdraw();
            r.Deposite();
        }
    }
}
