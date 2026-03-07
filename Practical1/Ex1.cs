//namespace Practical1
//{
//    internal class Program
//    {
//        public delegate double MathOperation(double a, double b);

//        private double Add(double a, double b) => a + b;
//        private double Subtract(double a, double b) => a - b;
//        private double Multiply(double a, double b) => a * b;
//        private double Divide(double a, double b) => b != 0 ? a / b : throw new DivideByZeroException("Cannot divide by zero.");

//        public void Example()
//        {
//            MathOperation operation = Add;

//            double result = operation(5, 3); // result will be 8

//            Console.WriteLine($"The result of the operation is: {result}");
//        }

//        static void Main(string[] args)
//        {
//            Program program = new Program();
//            program.Example();
//        }


//    }
//}