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


            //EmpManagement obj = new EmpManagement();
            //obj.EmpPerformance();
            //obj.Empprojects();
            //obj.EmpSal();

            //GenEx obj = new GenEx();
            //obj.M1(12,21);
            //obj.M2<int, int>(12, 2);
            //obj.M2<int, string>(12,"hi");
            //obj.M3<string>("hi");

            //GenClass<int> obj1 = new GenClass<int>();

            //obj1.M1(12);
            //obj1.M2(23);

            //   Collections obj = new Collections();
            //  obj.Arrayalist();

            //   DelegatesExample obj = new DelegatesExample();
            //obj.Add();
            //obj.Sub();
            //obj.Mul(12,2);
            //obj.Div(12,2);

            // cal1 c1 = new cal1(obj.Add);
            // cal1 c2 = new cal1(obj.Sub);
            //c1.Invoke();
            // c2.Invoke();

            // cal2 c3 = new cal2(obj.Mul);
            //cal2 c4 = new cal2(obj.Div);
            //c3.Invoke(12,2);
            // c4.Invoke(12,2);


            //cal1 c5 = new cal1(obj.Add);
            //c5 += new cal1(obj.Sub);
            //c5.Invoke();

            // cal2 c6 = new cal2(obj.Mul);
            // c6 += new cal2(obj.Div);
            //  c6 -= new cal2(obj.Rem);
            // c6.Invoke(12,2);


            // executers

            // sinle cast & muti cast
            // one instance of del is invoking one class member --> single

            //cal1 cal1 = () =>
            //{
            //    Console.WriteLine("some fun");
            //};
            //cal1.Invoke();

            //cal2 cal2 = (x, y) =>
            //{
            //    return x + y;
            //};
            //int res = cal2.Invoke(12, 2);
            //Console.WriteLine(res);

            // pre define delegates , action fun predicate


            /* Action<int, int> act = (x, y) =>
             {
                 Console.WriteLine(x + y);
             };
             act.Invoke(12, 2);

             Func<int, int, int> fun = (x, y) =>
             {
                 int z = x + y;
                 return z;
             };
             int res = fun.Invoke(12, 12);
             Console.WriteLine(res);

             Predicate<bool> pred = (x) =>
             {
                 return x;
             };

             bool result = pred.Invoke(true);
             Console.WriteLine(result);

             */


            // Main fun runs on a single thread --> top to bottom

            //MultiThread obj = new MultiThread();
            //Thread t1 = new Thread(obj.M1);
            //Thread t2 = new Thread(obj.M2);
            //t1.Start();
            //t2.Start();


            //Task t1 = Task.Run(() => Method1());

            //Task t2 = Task.Run(() => Method2());

            //await Task.WhenAll(t1, t2);

            //Console.WriteLine("All tasks completed");


            //WordCount obj = new WordCount();
            //Task t = new Task(obj.Exe1);
            //t.Start();
            //t.Wait();
            //Console.ReadLine();

            LINQExamples obj = new LINQExamples();
            obj.LinqEx();
        }

        static void Method1()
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

        static void Method2()
        {
            for (int i = 1; i <= 5; i++)
            {
                Console.WriteLine("Task 2: " + i);
            }
        }
    }
}
