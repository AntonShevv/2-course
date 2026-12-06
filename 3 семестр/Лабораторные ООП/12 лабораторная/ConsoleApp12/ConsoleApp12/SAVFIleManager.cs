using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Reflection;
using System.IO.Compression;
using ConsoleApp123;


namespace ConsoleApp1234
{
    internal static class SAVFileManager
    {
        public static void ScanDisk(string drivePath)
        {
            DirectoryInfo drive = new(drivePath);

            if (!drive.Exists)
            {
                Console.WriteLine($"Ошибка: Диск {drivePath} не найден");
                SAVLog.WriteToFile("Ошибка", drivePath, "Диск не найден");
                throw new DirectoryNotFoundException($"Диск {drivePath} не найден");
            }

            string scanDirPath = Path.Combine(drivePath, "test","SAVInspect");
            Directory.CreateDirectory(scanDirPath);
            SAVLog.WriteToFile("Создание директории", "SAVnspect", scanDirPath);

            string filePath = Path.Combine(scanDirPath, "savdirinfo.txt");
            using (StreamWriter writer = new(filePath))
            {
                writer.WriteLine("Файлы на диске:");
                foreach (var file in SafeGetFiles(drive))
                {
                    writer.WriteLine($"Файл: {file.FullName}");
                }

                writer.WriteLine("\nПапки на диске:");
                foreach (var directory in SafeGetDirectories(drive))
                {
                    writer.WriteLine($"Папка: {directory.FullName}");
                }
            }

            Console.WriteLine($"Файл {filePath} создан.");
            SAVLog.WriteToFile("Запись в файл", "savdirinfo.txt", filePath);

            string newFileName = $"renamed_savdirinfo.txt";
            string newFilePath = Path.Combine(scanDirPath, newFileName);

            File.Copy(filePath, newFilePath, overwrite: true);
            Console.WriteLine($"Копия файла создана и переименована: {newFilePath}");
            SAVLog.WriteToFile("Копирование файла", newFileName, newFilePath);

            File.Delete(filePath);
            Console.WriteLine($"Оригинальный файл удалён: {filePath}");
            SAVLog.WriteToFile("Удаление файла", filePath, "Удалён");
        }

        private static IEnumerable<FileInfo> SafeGetFiles(DirectoryInfo directory)
        {
            try
            {
                return directory.GetFiles("*", SearchOption.TopDirectoryOnly);
            }
            catch (UnauthorizedAccessException)
            {
                return Enumerable.Empty<FileInfo>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при доступе к файлам: {ex.Message}");
                SAVLog.WriteToFile("Ошибка доступа", "", ex.Message);
                return Enumerable.Empty<FileInfo>();
            }
        }

        private static IEnumerable<DirectoryInfo> SafeGetDirectories(DirectoryInfo directory)
        {
            try
            {
                return directory.GetDirectories("*", SearchOption.TopDirectoryOnly);
            }
            catch (UnauthorizedAccessException)
            {
                return Enumerable.Empty<DirectoryInfo>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при доступе к папкам: {ex.Message}");
                SAVLog.WriteToFile("Ошибка доступа", "", ex.Message);
                return Enumerable.Empty<DirectoryInfo>();
            }
        }

        public static void CopyFilesByExtension(string sourceDir, string targetDir, string extension)
        {
            DirectoryInfo source = new(sourceDir);
            DirectoryInfo target = new(targetDir);

            if (!source.Exists)
            {
                throw new DirectoryNotFoundException($"Исходный каталог {sourceDir} не найден");
            }

            if (!target.Exists)
            {
                target.Create();
            }

            foreach (var file in source.GetFiles($"*{extension}", SearchOption.TopDirectoryOnly))
            {
                string targetFilePath = Path.Combine(target.FullName, file.Name);
                file.CopyTo(targetFilePath, true);
            }

            Console.WriteLine($"Файлы с расширением {extension} скопированы в {target.FullName}");
            SAVLog.WriteToFile("Копирование файлов", extension, target.FullName);
        }

        public static void MoveDirectory(string sourceDir, string targetDir)
        {
            if (!Directory.Exists(sourceDir))
            {
                Console.WriteLine($"Ошибка: Каталог {sourceDir} не найден");
                SAVLog.WriteToFile("Ошибка перемещения", sourceDir, "Каталог не найден");
                throw new DirectoryNotFoundException($"Каталог {sourceDir} не найден");
            }

            try
            {
                Directory.Move(sourceDir, targetDir);
                Console.WriteLine($"Каталог {sourceDir} успешно перемещен в {targetDir}");
                SAVLog.WriteToFile("Перемещение каталога", sourceDir, targetDir);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при перемещении каталога: {ex.Message}");
                SAVLog.WriteToFile("Ошибка перемещения", sourceDir, ex.Message);
                throw;
            }
        }

        public static void CreateZip(string sourceDir, string zipPath)
        {
            if (!Directory.Exists(sourceDir))
            {
                throw new DirectoryNotFoundException($"Каталог {sourceDir} не найден");
            }

            if (File.Exists(zipPath))
            {
                File.Delete(zipPath);
            }

            ZipFile.CreateFromDirectory(sourceDir, zipPath);
            Console.WriteLine($"Каталог {sourceDir} заархивирован в {zipPath}");
            SAVLog.WriteToFile("Создание архива", sourceDir, zipPath);
        }

        public static void ExtractZip(string zipPath, string extractDir)
        {
            if (!File.Exists(zipPath))
            {
                throw new FileNotFoundException($"Архив {zipPath} не найден");
            }

            if (!Directory.Exists(extractDir))
            {
                Directory.CreateDirectory(extractDir);
            }

            ZipFile.ExtractToDirectory(zipPath, extractDir);
            Console.WriteLine($"Архив {zipPath} распакован в {extractDir}");
            SAVLog.WriteToFile("Распаковка архива", zipPath, extractDir);
        }
    }
}
