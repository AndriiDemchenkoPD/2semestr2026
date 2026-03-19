using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practial3
{
    internal class Task5_fileanalyzer
    {
        public void Run(string[] args)
        {
            string path;

            if (args.Length > 0)
            {
                path = args[0];
            }
            else
            {
                Console.Write("Введіть шлях до папки: ");
                path = Console.ReadLine();
            }

            if (string.IsNullOrWhiteSpace(path) || !Directory.Exists(path))
            {
                Console.WriteLine("Помилка: вказана папка не існує.");
                Console.ReadLine();
                return;
            }

            int folderCount = 0;
            int fileCount = 0;
            long totalSize = 0;
            string largestFileName = "";
            long largestFileSize = 0;

            Analyze(path, ref folderCount, ref fileCount, ref totalSize, ref largestFileName, ref largestFileSize);

            Console.WriteLine();
            Console.WriteLine("Analyzing: " + path);
            Console.WriteLine("──────────────────────────────");
            Console.WriteLine("Folders:      " + folderCount);
            Console.WriteLine("Files:        " + fileCount);
            Console.WriteLine("Total size:   " + FormatSize(totalSize));
            Console.WriteLine("Largest file: " + (largestFileName == "" ? "—" : largestFileName));
            Console.WriteLine("──────────────────────────────");

            Console.ReadLine();
        }

        private void Analyze(string directory, ref int folderCount, ref int fileCount, ref long totalSize, ref string largestFileName, ref long largestFileSize)
        {
            try
            {
                foreach (string file in Directory.GetFiles(directory))
                {
                    try
                    {
                        FileInfo fi = new FileInfo(file);
                        fileCount++;
                        totalSize += fi.Length;

                        if (fi.Length > largestFileSize)
                        {
                            largestFileSize = fi.Length;
                            largestFileName = fi.Name;
                        }
                    }
                    catch (UnauthorizedAccessException) { }
                }

                foreach (string subDir in Directory.GetDirectories(directory))
                {
                    try
                    {
                        folderCount++;
                        Analyze(subDir, ref folderCount, ref fileCount, ref totalSize, ref largestFileName, ref largestFileSize);
                    }
                    catch (UnauthorizedAccessException) { }
                }
            }
            catch (UnauthorizedAccessException) { }
        }

        private string FormatSize(long bytes)
        {
            if (bytes < 1024)
                return bytes + " байт";
            else if (bytes < 1024 * 1024)
                return (bytes / 1024.0).ToString("F2") + " KB";
            else if (bytes < 1024L * 1024 * 1024)
                return (bytes / 1024.0 / 1024.0).ToString("F2") + " MB";
            else
                return (bytes / 1024.0 / 1024.0 / 1024.0).ToString("F2") + " GB";
        }
    }
}
