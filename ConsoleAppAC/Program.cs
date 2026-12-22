using System.Net.Http.Headers;
using ClassLibraryAC;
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

            //RBIBank r = new RBIBank();
            //r.Withdraw();
            //r.Deposite();

            //Orders o = new Orders();
            //o.Sales();
            //o.Inventory();

            //ExtesionMethod obj = new ExtesionMethod();
            //obj.M1();
            //obj.M2();
            //obj.M3();

            // RefoutKeywords refoutKeywords = new RefoutKeywords();   
            //  refoutKeywords.Exe();

            //  (int x, string y)=   refoutKeywords.M5();
            //Console.WriteLine(x);
            // Console.WriteLine(y);
            // refoutKeywords.Cali(10, 5, out int add, out int sub);
            // Console.WriteLine(add);
            //Console.WriteLine(sub);

            // refoutKeywords.Test();



            //  Exceptionhandling obj = new Exceptionhandling();
            // obj.Div();


            //try
            //{
            //    Props.x_ = 10;
            //    Props.y_ = 20;
            //    Props.add();
            //    int z = Props.x_ + Props.y_;
            //    Console.WriteLine("The value of z is: " + z);

            //}
            //catch (Exception ex)
            //{
            //    Console.WriteLine(ex.Message);
            //}


            EmpManagement obj = new EmpManagement();
            obj.EmpPerformance();
            obj.Empprojects();
            obj.EmpSal();
        }
    }
}
