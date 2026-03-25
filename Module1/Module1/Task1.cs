using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Module1
{
    public class Task1
    {
        public delegate string TextOperation(string input);

        public void ProcessFile(string inputFile, string outputFile, TextOperation operation)
        {
            string[] lines = File.ReadAllLines(inputFile);

            using (StreamWriter writer = new StreamWriter(outputFile, true)) 
            {
                foreach (string line in lines)
                {
                    string result = operation(line);
                    writer.WriteLine(result);
                }
            }
        }


        public string ToUpperCase(string input)
        {
            return input.ToUpper();
        }

        public string CountCharacters(string input)
        {
            return $"Кількість символів: {input.Length}";
        }

        public string CountWords(string input)
        {
            string[] words = input.Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            return $"Кількість слів: {words.Length}";
        }

    }
}
