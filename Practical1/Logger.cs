//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace Practical1
//{
//    internal class Logger
//    {
//        public Action<string> LogHandler { get; set; }

//        public void Log(string message)
//        {
//            LogHandler?.Invoke(message);
//        }


//    }

//    public class Program
//    {
//        static void Main(string[] args)
//        {
//            Logger logger = new Logger();
//            logger.LogHandler = message => Console.WriteLine($"Log: {message}");
//            logger.Log("This is a test log message.");
//            logger.LogHandler = message => Console.WriteLine(message.ToUpper());
//            logger.Log("This is another test log message.");
//        }
//    }
//}
