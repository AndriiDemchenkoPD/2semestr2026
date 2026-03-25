namespace Module1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //string inputFile = "textPD23.txt";


            //string outputFile = "resultPD23.txt";

            //Task1 task = new Task1();

            //task.ProcessFile(inputFile, outputFile, task.ToUpperCase);
            //task.ProcessFile(inputFile, outputFile, task.CountCharacters);
            //task.ProcessFile(inputFile, outputFile, task.CountWords);

            string logFilePath = "logPD23.txt";

            Task2.MessagePublisher publisher = new Task2.MessagePublisher();
            Task2.FileLogger logger = new Task2.FileLogger(logFilePath);

            for (int i = 1; i <= 4; i++)
            {
                Console.Write($"Введіть рядок {i}: ");
                string input = Console.ReadLine();
                publisher.Send(input); 
            }

            Console.WriteLine($"Повідомлення записані у файл: {logFilePath}");

            Console.WriteLine(Path.GetFullPath(logFilePath));










        }
    }
}
