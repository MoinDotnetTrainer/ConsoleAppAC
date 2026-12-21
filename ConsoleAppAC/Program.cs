namespace ConsoleAppAC
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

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
        }
    }
}
