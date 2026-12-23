using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppAC
{
    public class Student
    {
        public int ID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Branch { get; set; }
        public int? Salary { get; set; }
    }
    internal class LINQExamples
    {
        public void LinqEx()
        {

            List<Student> listStudents = new List<Student>()
            {
                new Student{ID= 101,FirstName = "Preety",LastName = "Tiwary",Branch = "CSE",Salary=5324},
                new Student{ID= 102,FirstName = "Preety",LastName = "Agrawal",Branch = "ETC",Salary=123},
                new Student{ID= 103,FirstName = "Priyanka",LastName = "Dewangan",Branch = "ETC",Salary=24565},
                new Student{ID= 104,FirstName = "Hina",LastName = "Sharma",Branch = "ETC",Salary=324},
                new Student{ID= 105,FirstName = "Anugrag",LastName = "Mohanty",Branch = "CSE",Salary=36},
                new Student{ID= 106,FirstName = "Anurag",LastName = "Sharma",Branch = "CSE",Salary=45},
                new Student{ID= 107,FirstName = "Pranaya",LastName = "Kumar",Branch = "CSE", Salary = 324},
                new Student{ID= 108,FirstName = "Manoj",LastName = "Kumar",Branch = "ETC", Salary = 43},
                new Student{ID= 109,FirstName = "Pranaya",LastName = "Rout",Branch = "ETC", Salary = 23},
                new Student{ID= 110,FirstName = "Saurav",LastName = "Rout",Branch = "CSE", Salary = 6565}
            };

            int[] arr = { 324, 324, 5, 4356, 456, 657, 68, 69, 70, 980, 5, 476, 7, 8, 68, 7, 8, 68, };
            List<int> list = new List<int> { 4, 456, 76, 8, 798, 900, 45, 4545 };


            // XML,RDBMS, Efcore

            // In sql Select * from tblname;
            // Select * from tbl where id=23;
            // Select ID ,name from tbl;

            var res = from s in listStudents select s;
            var res1 = from s in listStudents where s.Branch == "ETC" select s;
            var res2 = from s in listStudents
                       select new Student
                       {
                           ID = s.ID,
                           FirstName = s.FirstName
                       };
            var res3 = from s in listStudents
                       where s.Branch == "CSE"
                       select new Student
                       {
                           ID = s.ID,
                           FirstName = s.FirstName
                       };

            var andex = from s in listStudents where s.FirstName == "Preety" && s.LastName == "Tiwary" select s;
            var or = from s in listStudents where s.FirstName == "Preety" || s.LastName == "Rout" select s;
            //Liststudents --> source -> S --> return s; 

            foreach (var item in or)
            {
                //  Console.WriteLine($"Id is {item.ID} ,name is {item.FirstName} last name is {item.LastName} Branch is {item.Branch} Sal is {item.Salary}");
            }


            var res4 = from s in arr select s;
            var res5 = from s in arr where s > 50 select s;
            var res6 = from s in arr where s < 50 select s;


            foreach (var item in res6)
            {
                //  Console.WriteLine(item);
            }


            object[] obj = { 234, 43, 645, 665, 75, true, false, 243.456, 45.76, "HI", "Hello" };


            var typeofEx = obj.OfType<double>().ToList();
            foreach (var item in typeofEx)
            {
                //Console.WriteLine(item);
            }


            var dis = (from s in arr select s).Distinct();
            var disby = (from s in arr select s).DistinctBy(x => x > 50);
            foreach (var item in disby)
            {
                //Console.WriteLine(item);
            }
            var disbyex = (from s in listStudents select s).DistinctBy(x => x.LastName);
            var disbybranch = (from s in listStudents select s).DistinctBy(x => x.Branch);


            foreach (var item in disbybranch)
            {
                //Console.WriteLine($"Id is {item.ID} ,name is {item.FirstName} last name is {item.LastName} Branch is {item.Branch} Sal is {item.Salary}");
            }


            int[] arr1 = { 324, 324, 5, 4356, 456, 657, 68, 69, 70, 980, 5, 476, 7, 8, 68, 7, 8, 68, };


            var max = (from s in arr1 select s).Max();
            var min = (from s in arr1 select s).Min();
            var sum = (from s in arr1 select s).Sum();
            var count = (from s in arr1 select s).Count();

            var maxby = (from s in listStudents select s).MaxBy(x => x.Salary);
            //Console.WriteLine(maxby.FirstName);


            // all any contains --> Bool value

            var all = (from s in arr1 select s).All(x => x > 0);//T
                                                                //Console.WriteLine(all);
                                                                //

            var allex1 = (from s in listStudents select s).All(x => x.Salary > 10000);

            var allex2 = (from s in listStudents select s).All(x => x.FirstName == "Preety");


            var any = (from s in arr1 select s).Any(x => x > 50);
            var anyex1 = (from s in listStudents select s).Any(x => x.Salary > 10000);

            var anyex2 = (from s in listStudents select s).Any(x => x.FirstName == "Preety");



            var contains = (from s in arr1 select s).Contains(50);
            // Console.WriteLine(contains);


            // first last 
            // single

            int[] arr2 = { 49, 55, 324, 324, 5, 4356, 456, 657, 68, 69, 70, 980, 5, 476, 7, 8, 68, 7, 8, 68, };


            var first = (from s in arr2 select s).First();
            var first1 = (from s in arr2 select s).First(x => x > 50);
            // var first2 = (from s in arr2 select s).First(x => x < -50); //error
            var first2 = (from s in arr2 select s).FirstOrDefault(x => x < -50);

            // last lastordefault
            // Console.WriteLine(first2);


            int[] arr3 = { 55, 66, 77, 88, 99, 23, 436, 4, 76, 7, 86, 1000 };
            var single = (from s in arr3 select s).Single(x => x > 500);
            //  Console.WriteLine(single);

            var eleat = (from s in arr3 select s).ElementAt(2);
            var eledef = (from s in arr3 select s).ElementAtOrDefault(200);
            //   Console.WriteLine(eledef);


            var take = (from s in arr3 select s).Take(4);
            var skip = (from s in arr3 select s).Skip(4);



            var t1 = from s in arr3 where s > 50 select s;
            var takewhile = (from s in arr3 select s).TakeWhile(x => x > 50);
            var skipwhile = (from s in arr3 select s).SkipWhile(x => x > 50);


            var takelast = (from s in arr3 select s).TakeLast(6);
            var skiplast = (from s in arr3 select s).SkipLast(5);


            foreach (var item in takewhile)
            {
                //  Console.WriteLine(item);
            }


            int[] s1 = { 456, 6, 86, 879, 9, 7, 67, 65, 45, 32, 100 };
            int[] s2 = { 456, 6, 86, 879, 9, 7, 67, 65, 45, 32, 45, 45, 43, 43232, 44 };
            var union = s1.Union(s2);  // 1 result set , no dup
            var concat = s1.Concat(s2);  // 1 result set , with dup
            var intersect = s1.Intersect(s2);  // 1 result set , with dup
            var except = s1.Except(s2);  // 1 result set , with dup
            foreach (var item in except)
            {
                //Console.WriteLine(item);
            }

            // union vs unionby

            List<Student> listEx = new List<Student>()
            {
                new Student{ID= 101,FirstName = "Preety",LastName = "Tiwary",Branch = "CSE",Salary=5324},
                new Student{ID= 102,FirstName = "Preety",LastName = "Agrawal",Branch = "ETC",Salary=123},
                new Student{ID= 103,FirstName = "Priyanka",LastName = "Dewangan",Branch = "ETC",Salary=24565},
                new Student{ID= 104,FirstName = "Hina",LastName = "Sharma",Branch = "ETC",Salary=324},
                new Student{ID= 105,FirstName = "Anugrag",LastName = "Mohanty",Branch = "CSE",Salary=36},
                new Student{ID= 106,FirstName = "Anurag",LastName = "Sharma",Branch = "CSE",Salary=45},
                new Student{ID= 107,FirstName = "Pranaya",LastName = "Kumar",Branch = "CSE", Salary = 324},
                new Student{ID= 108,FirstName = "Manoj",LastName = "Kumar",Branch = "ETC", Salary = 43},
                new Student{ID= 109,FirstName = "Pranaya",LastName = "Rout",Branch = "ETC", Salary = 23},
                new Student{ID= 110,FirstName = "Saurav",LastName = "Rout",Branch = "CSE", Salary = 6565}
            };

            var orderby = from s in listEx orderby s.FirstName select s;
            var orderbydesc = from s in listEx orderby s.FirstName descending select s;

            var thenby = listEx.OrderBy(x => x.FirstName)
                               .ThenBy(x => x.LastName);
            foreach (var item in thenby)
            {
                Console.WriteLine($"Id is {item.ID} ,name is {item.FirstName} last name is {item.LastName} Branch is {item.Branch} Sal is {item.Salary}");
            }

            var Unionby = listEx.UnionBy(listEx, x => x.LastName);

            foreach (var item in Unionby)
            {
                //Console.WriteLine($"Id is {item.ID} ,name is {item.FirstName} last name is {item.LastName} Branch is {item.Branch} Sal is {item.Salary}");
            }


            // group by vs lookup

            var groupby = from s in listEx group s by s.Branch;// key and value // lazy

            var lookup = (from s in listEx select s).ToLookup(x => x.Branch); // immediate

            listEx.Add(new Student { ID = 111, FirstName = "Amitha", LastName = "Ambati", Branch = "CSE", Salary = 6565 });

            // immediate exe
            // lazy exe

            //Console.WriteLine("Ex on Group by");
            foreach (var item in groupby) // this point exe
            {
                //  Console.WriteLine(item.Key);
                foreach (var data in item)
                {
                    //   Console.WriteLine($"Id is {data.ID} ,name is {data.FirstName} last name is {data.LastName} Branch is {data.Branch} Sal is {data.Salary}");
                }
            }


            //Console.WriteLine("Ex on lookup");
            foreach (var item in lookup)
            {
                // Console.WriteLine(item.Key);
                foreach (var data in item)
                {
                    //    Console.WriteLine($"Id is {data.ID} ,name is {data.FirstName} last name is {data.LastName} Branch is {data.Branch} Sal is {data.Salary}");
                }
            }
        }
    }
}
