using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Practial3
{
    public class Task1
    {
        private string inputFile = "story.txt";
        private string outputFile = "report.txt";
        private int lineCount = 0;
        private int wordCount = 0;
        private int charCount = 0;

        public void Run()
        {
            if (!File.Exists(inputFile))
            {
                using (StreamWriter sw = new StreamWriter(inputFile))
                {
                    sw.WriteLine("<html> <body> </body> </html>");
                    sw.WriteLine("1234567890");
                }
                Console.WriteLine("Файл story.txt створено!");
            }

            using (StreamReader reader = new StreamReader(inputFile))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    lineCount++;
                    charCount += line.Length;
                    string[] words = line.Split(new char[] { ' ', '\t' },
                                      StringSplitOptions.RemoveEmptyEntries);
                    wordCount += words.Length;
                }
            }

            using (StreamWriter writer = new StreamWriter(outputFile))
            {
                writer.WriteLine($"Кількість рядків: {lineCount}");
                writer.WriteLine($"Кількість слів: {wordCount}");
                writer.WriteLine($"Кількість символів: {charCount}");
            }

            Console.WriteLine("Готово! Результат збережено у report.txt");
            Console.WriteLine($"Рядків:   {lineCount}");
            Console.WriteLine($"Слів:     {wordCount}");
            Console.WriteLine($"Символів: {charCount}");
        }
    }
}