using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practial3
{
    internal class Task2
    {
        private string folderPath = @"C:\Windows\System32";

        public void Run()
        {
            if (!Directory.Exists(folderPath))
            {
                Console.WriteLine("Папку не знайдено!");
                return;
            }

            Console.WriteLine($"=== Інспектор папки: {folderPath} ===\n");

            Console.WriteLine("--- ПІДПАПКИ ---");
            string[] subDirs = Directory.GetDirectories(folderPath);
            if (subDirs.Length == 0)
            {
                Console.WriteLine("Підпапок немає.");
            }
            else
            {
                foreach (string dir in subDirs)
                {
                    Console.WriteLine($"[папка] {Path.GetFileName(dir)}");
                }
            }

            Console.WriteLine($"\nВсього підпапок: {subDirs.Length}\n");

            Console.WriteLine("--- ФАЙЛИ ---");
            string[] files = Directory.GetFiles(folderPath);
            if (files.Length == 0)
            {
                Console.WriteLine("Файлів немає.");
            }
            else
            {
                foreach (string file in files)
                {
                    FileInfo info = new FileInfo(file);
                    Console.WriteLine($"[файл] {info.Name}");
                    Console.WriteLine($"       Розмір: {info.Length} байт");
                    Console.WriteLine($"       Створено: {info.CreationTime}");
                    Console.WriteLine();
                }
            }

            Console.WriteLine($"Всього файлів: {files.Length}");
        }
    }
}
