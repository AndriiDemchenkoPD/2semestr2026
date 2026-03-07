//namespace Practical1
//{
//    internal class Ex4
//    {
//        private double Add(double a, double b) => a + b;

//        public void Example()
//        {
//            Func<double, double, double> operation = Add;
//            double result = operation(5, 3);
//            Console.WriteLine($"The result of the operation is: {result}");

//            List<string> students = new List<string> { "Alice", "Bob", "Charlie", "David" };
//            List<string> namesStartsWithA = students.FindAll(name => name.StartsWith("A"));

//            Console.WriteLine("Students whose names start with 'A':");
//            foreach (string name in namesStartsWithA)
//            {
//                Console.WriteLine(name);
//            }
//        }

//        public static void Main(string[] args)
//        {
//            Ex4 ex4 = new Ex4();
//            ex4.Example();
//        }
//    }
//}