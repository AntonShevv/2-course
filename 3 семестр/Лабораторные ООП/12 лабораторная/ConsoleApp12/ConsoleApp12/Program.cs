using System;
using System.IO;
using ConsoleApp1234;

namespace ConsoleApp123
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Информация о дисках:");
            SAVDiskInfo.DiskInfo();

            Console.WriteLine();
            Console.WriteLine("Информация о файле:");
            SAVFileInfo.FileInfo();

            Console.WriteLine();
            Console.WriteLine("Информация о директории");
            SAVDirInfo.GetDirInfo(@"C:\test");

            Console.WriteLine();
            string drivePath = @"C:\";
            string newPath = Path.Combine(drivePath, "test");

            try
            {
                Console.WriteLine("Запуск сканирования диска");


                SAVFileManager.ScanDisk(drivePath);

                Console.WriteLine("\nСканирование диска завершено");


                string sourceDir = Path.Combine(drivePath, "test");
                string targetDir = Path.Combine(newPath, "SAVInspect", "SAVFiles");
                string fileExtension = ".txt";

                SAVFileManager.CopyFilesByExtension(sourceDir, targetDir, fileExtension);
                Console.WriteLine($"Файлы с расширением {fileExtension} скопированы в {targetDir}.");

                string newTargetDir = Path.Combine(newPath, "SAVFilesMoved");
                SAVFileManager.MoveDirectory(targetDir, newTargetDir);
                Console.WriteLine($"Директория перемещена в {newTargetDir}.");

                string zipPath = Path.Combine(newPath, "SAVFiles.zip");
                SAVFileManager.CreateZip(newTargetDir, zipPath);

                string extractDir = Path.Combine(newPath, "ExtractedFiles");
                SAVFileManager.ExtractZip(zipPath, extractDir);

                Console.WriteLine("\nВсе операции выполнены успешно.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }

            Console.WriteLine("\nПоиск записей");
            DateTime startDate = new DateTime(2024, 1, 1, 0, 0, 0);
            DateTime endDate = new DateTime(2024, 12, 31, 23, 0, 0);
            SAVLog.FindTextLogByRangeDate(startDate, endDate);

            Console.WriteLine("\nПоиск записей по ключевому слову");
            SAVLog.FindTextLogByKeyword("копирование");

            Console.WriteLine("\nПодсчет общего числа записей в логе:");
            SAVLog.CountLogEntries();

        }
    }
}
