using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using ConsoleApp123;
using System.Reflection;

namespace ConsoleApp123
{
    internal static class SAVDirInfo
    {
        public static void GetDirInfo(string dirName)
        {
            try
            {
                DirectoryInfo dirInfo = new DirectoryInfo(dirName);

                if (dirInfo.Exists)
                {
                    Console.WriteLine($"Имя каталога: {dirInfo.Name}");
                    Console.WriteLine($"Полный путь: {dirInfo.FullName}");
                    Console.WriteLine($"Время создания: {dirInfo.CreationTime}");
                    Console.WriteLine($"Корневой каталог: {dirInfo.Root}");
                    Console.WriteLine($"Родительский каталог: {dirInfo.Parent}");
                    Console.WriteLine($"Количество файлов: {dirInfo.GetFiles().Length}");
                    Console.WriteLine($"Количество подкаталогов: {dirInfo.GetDirectories().Length}");
                    SAVLog.WriteToFile(MethodBase.GetCurrentMethod().Name, MethodBase.GetCurrentMethod().DeclaringType.Name);
                }
                else
                {
                    Console.WriteLine($"Каталог '{dirName}' не найден.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        
        }

    }
}