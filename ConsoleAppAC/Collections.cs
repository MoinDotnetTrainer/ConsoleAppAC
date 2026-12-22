using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppAC
{
    internal class Collections
    {
        // gen coll 
        //Non gen coll
        // <>

        public void List() { 
        List<int> list = new List<int>();   // dynamic array
            list.Add(0);
            list.Add(4);
            list.Add(450);
            list.Add(564);
            list.Add(450);
            list.Add(0);
            list.Add(4);
            list.Add(450);
            list.Add(564);
            list.Add(450);
            list.Add(443);
            list.Add(443);
            list.Add(340);
            list.Add(445);
            list.Add(44550);
            list.Add(54564);
            list.Add(4550);
            list.Add(5443);
            list.Add(1450);
            list.Add(4243);
            list.Add(3140);
            list.Add(4345);
            list.Add(434550);
            list.Add(534564);
            list.Add(45343);
            list.Remove(340); // DSA
            list.RemoveAt(2);
            list.Insert(0, 123);
           

            foreach (var item in list)
            {
                Console.WriteLine(item);
            }


        }

        public void HashSet() { 
        HashSet<int> ints = new HashSet<int>();
            ints.Add(0);
            ints.Add(4);
            ints.Add(450);
            ints.Add(564);
            ints.Add(450);
            ints.Add(0);
            ints.Add(4);
            ints.Add(450);
            ints.Add(564);
            ints.Add(450);
            ints.Add(443);
            ints.Add(443);

            ints.Add(445);
            ints.Add(44550);
            ints.Add(54564);
            ints.Add(4550);
            ints.Add(5443);
            ints.Add(1450);
            ints.Add(4243);
            ints.Add(3140);
            ints.Add(4345);
            ints.Add(434550);
            ints.Add(534564);
            ints.Add(45343);

            foreach (var item in ints)
            {
                Console.WriteLine(item);
            }
        }

        public void sortedSet()
        {
            SortedSet<int> ints = new SortedSet<int>();
            ints.Add(0);
            ints.Add(4);
            ints.Add(450);
            ints.Add(564);
            ints.Add(450);
            ints.Add(0);
            ints.Add(4);
            ints.Add(450);
            ints.Add(564);
            ints.Add(450);
            ints.Add(443);
            ints.Add(443);

            ints.Add(445);
            ints.Add(44550);
            ints.Add(54564);
            ints.Add(4550);
            ints.Add(5443);
            ints.Add(1450);
            ints.Add(4243);
            ints.Add(3140);
            ints.Add(4345);
            ints.Add(434550);
            ints.Add(534564);
            ints.Add(45343);

            foreach (var item in ints)
            {
                Console.WriteLine(item);
            }
        }

        public void Arrayalist() {
            ArrayList obj = new ArrayList();
            obj.Add(12);
            obj.Add("hi");
            obj.Add(true);

            foreach (var item in obj)
            {
                Console.WriteLine(item);
            }
        }
    }
}
