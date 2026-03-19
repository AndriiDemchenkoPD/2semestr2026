using System;
using System.Collections.Generic;
using System.IO;

namespace Practial3
{
    internal class Task4_recursion
    {
        public void Run()
        {
            Console.Write("Введіть шлях до папки cache: ");
            string? path = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(path) || !Directory.Exists(path))
            {
                Console.WriteLine("Вказана папка не існує або шлях порожній.");
                Console.ReadLine();
                return;
            }

            int deletedCount = 0;
            long deletedSize = 0;

            Console.WriteLine("\n[Рекурсивний варіант]");
            ClearCacheRecursive(path, ref deletedCount, ref deletedSize);

            PrintReport(deletedCount, deletedSize);
            Console.ReadLine();
        }


        private void ClearCacheRecursive(string directory, ref int count, ref long size)
        {
            try
            {
                foreach (string file in Directory.GetFiles(directory))
                {
                    try
                    {
                        FileInfo fileInfo = new FileInfo(file);
                        long fileSize = fileInfo.Length;

                        File.Delete(file);

                        count++;
                        size += fileSize;
                        Console.WriteLine("Видалено: " + file);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Помилка при видаленні " + file + ": " + ex.Message);
                    }
                }

                foreach (string subdirectory in Directory.GetDirectories(directory))
                {
                    ClearCacheRecursive(subdirectory, ref count, ref size);
                }
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("Немає доступу до папки: " + directory);
            }
        }

        private void PrintReport(int count, long size)
        {
            Console.WriteLine("\n========== ЗВІТ ==========");
            Console.WriteLine("Видалено файлів: " + count);
            Console.WriteLine("Звільнено місця: " + FormatSize(size));
            Console.WriteLine("===========================");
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
