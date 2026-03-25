using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Module1
{
    public class Task2
    {
        public class MessagePublisher
        {
            public event Action<string> MessageSent;

            public void Send(string message)
            {
                MessageSent?.Invoke(message);
            }
        }

        public class FileLogger
        {
            private string filePath;
            public FileLogger(string filePath)
            {
                this.filePath = filePath;
            }
            public void LogMessage(string message)
            {
                using (StreamWriter writer = new StreamWriter(filePath, true))
                {
                    writer.WriteLine(message);
                }
            }
        }
    }
}
