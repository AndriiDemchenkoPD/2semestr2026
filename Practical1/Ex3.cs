//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace Practical1
//{
//    internal class Ex3
//    {
//        public delegate bool FilterPredicate(int number);

//        public void FilterArray(int[] numbers, FilterPredicate predicate)
//        {
//            foreach (int number in numbers)
//            {
//                if (predicate(number))
//                {
//                    Console.WriteLine(number);
//                }
//            }
//        }

//        static void Main(string[] args)
//        {
//            Ex3 ex3 = new Ex3();
//            int[] numbers = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
//            Console.WriteLine("Even numbers:");
//            ex3.FilterArray(numbers, number => number % 2 == 0);
//            Console.WriteLine("Numbers greater than 5:");
//            ex3.FilterArray(numbers, number => number > 5);
//            Console.WriteLine("Odd numbers:");
//            ex3.FilterArray(numbers, delegate (int n) { return n % 2 != 0; });
//        }
//    }
//}
