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
    public static class SAVFileInfo
    {
        public static void FileInfo()
        {
            string path = @"C:\test\a.txt";

            try
            {
                FileInfo fileInfo = new FileInfo(path);
                
                if (fileInfo.Exists)
                {
                    Console.WriteLine($"Имя файла: {fileInfo.Name}");
                    Console.WriteLine($"Полный путь: {fileInfo.DirectoryName}");
                    Console.WriteLine($"Расширение: {fileInfo.Extension}");
                    Console.WriteLine($"Время создания: {fileInfo.CreationTime}");
                    Console.WriteLine($"Размер: {fileInfo.Length} байт");
                    Console.WriteLine($"Время последнего доступа к файлу: {fileInfo.LastAccessTime}");
                    Console.WriteLine($"Время последнего изменения файла: {fileInfo.LastWriteTime}");
                    SAVLog.WriteToFile(MethodBase.GetCurrentMethod().Name, MethodBase.GetCurrentMethod().DeclaringType.Name);
                }
                else
                {
                    Console.WriteLine($"Файл '{path}' не найден.");
                }
            }
            catch (Exception e)
            {
                Console.WriteLine($"Ошибка: {e.Message}");
            }
        }
    }
}