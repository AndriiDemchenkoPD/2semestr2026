using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practical1
{
    internal class Ex6
    {
        public delegate bool Validator(string input);

        public static Validator GetValidator(int minLength)
        {
            return input => input != null && input.Length >= minLength;
        }

        static void Main(string[] args)
        {
            Validator passwordValidator = GetValidator(8);
            Validator loginValidator = GetValidator(3);

            string[] testInputs = { "pass", "password123", "us", "user" };

            Console.WriteLine("Password Validation:");
            foreach (var input in testInputs)
            {
                Console.WriteLine($"Input: '{input}' - Valid: {passwordValidator(input)}");
            }

            Console.WriteLine("Login Validation:");
            foreach (var input in testInputs)
            {
                Console.WriteLine($"Input: '{input}' - Valid: {loginValidator(input)}");
            }
        }
    }
}
