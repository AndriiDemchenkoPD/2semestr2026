//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace Practical1
//{
//    internal class Ex2
//    {
//        public delegate void NotificationHandler(string message);

//        public void SendEmail(string message)
//        {
//            Console.WriteLine($"Email sent {message}");
//        }

//        public void SendSMS(string message)
//        {
//            Console.WriteLine($"SMS sent: {message}");
//        }

//        public void Example()
//        {
//            NotificationHandler notificationHandler = SendEmail;
//            notificationHandler += SendSMS;
//            notificationHandler("Test not");
//        }

//        static void Main(string[] args)
//        {
//            Ex2 ex2 = new Ex2();
//            ex2.Example();
//        }
//    }
//}
