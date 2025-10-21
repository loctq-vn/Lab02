using System;
using System.IO;

namespace Bai2
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Nhap duong dan thu muc: ");
            string path = Console.ReadLine();
            if (Directory.Exists(path))
            {
                Console.WriteLine($"\nDirectory of {path}");
                string[] files = Directory.GetFiles(path);
                string[] dirs = Directory.GetDirectories(path);
                if (files.Length > 0)
                {
                    foreach (string file in files)
                    {
                        Console.WriteLine("\t" + Path.GetFileName(file));
                    }
                }
                if (dirs.Length > 0)
                {
                    foreach (string dir in dirs)
                    {
                        Console.WriteLine("\t" + Path.GetFileName(dir));
                    }
                }
                Console.WriteLine($"{files.Length} File(s)");
                Console.WriteLine($"{dirs.Length} Dir(s)");
            }
            else
            {
                Console.WriteLine("\nThu muc khong ton tai.");
            }
        }
    }
}