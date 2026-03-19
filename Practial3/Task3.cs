using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practial3
{
    internal class Task3
    {
        public void Run()
        {
            Console.Write("Введіть шлях до папки: ");
            string path = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(path) || !Directory.Exists(path))
            {
                Console.WriteLine("Вказана папка не існує або шлях порожній.");
                Console.ReadLine();
                return;
            }

            try
            {
                FileInfo largest = GetLargestFile(path);

                if (largest == null)
                {
                    Console.WriteLine("Файлів не знайдено.");
                }
                else
                {
                    Console.WriteLine("\nName: " + largest.Name);
                    Console.WriteLine("Size: " + FormatSize(largest.Length));
                    Console.WriteLine("Path: " + largest.FullName);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Помилка при обробці: " + ex.Message);
            }

            Console.ReadLine();
        }

        private FileInfo? GetLargestFile(string directory)
        {
            FileInfo? largest = null;

            try
            {
                foreach (string file in Directory.GetFiles(directory))
                {
                    try
                    {
                        FileInfo fileInfo = new FileInfo(file);
                        if (largest == null || fileInfo.Length > largest.Length)
                        {
                            largest = fileInfo;
                        }
                    }
                    catch (UnauthorizedAccessException)
                    {
                        Console.WriteLine("Немає доступу до файлу: " + file);
                    }
                }

                foreach (string subdirectory in Directory.GetDirectories(directory))
                {
                    try
                    {
                        FileInfo? subLargest = GetLargestFile(subdirectory);
                        if (subLargest != null && (largest == null || subLargest.Length > largest.Length))
                        {
                            largest = subLargest;
                        }
                    }
                    catch (UnauthorizedAccessException)
                    {
                        Console.WriteLine("Немає доступу до папки: " + subdirectory);
                    }
                }
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("Немає доступу до папки: " + directory);
            }

            return largest;
        }

        private string FormatSize(long bytes)
        {
            if (bytes < 1024)
                return bytes + " байт";
            else if (bytes < 1024 * 1024)
                return (bytes / 1024.0).ToString("F2") + " КБ";
            else if (bytes < 1024 * 1024 * 1024)
                return (bytes / 1024.0 / 1024.0).ToString("F2") + " МБ";
            else
                return (bytes / 1024.0 / 1024.0 / 1024.0).ToString("F2") + " ГБ";
        }
    }
}
