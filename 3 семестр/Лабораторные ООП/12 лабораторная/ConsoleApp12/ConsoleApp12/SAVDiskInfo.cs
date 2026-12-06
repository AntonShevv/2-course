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
    internal static class SAVDiskInfo
    {
        public static void DiskInfo()
        {
            var allDrives = DriveInfo.GetDrives();
            foreach (DriveInfo drive in allDrives)
            {
                Console.WriteLine($"Имя диска : {drive.Name}");
                Console.WriteLine($"Свободное место на диске : {drive.AvailableFreeSpace}");
                Console.WriteLine($"Файловая система : {drive.DriveFormat}");
                if (drive.IsReady)
                {
                    Console.WriteLine($"Объем диска: {drive.TotalSize}");
                    Console.WriteLine($"Свободное пространство: {drive.TotalFreeSpace}");
                    Console.WriteLine($"Метка: {drive.VolumeLabel}");
                }
                SAVLog.WriteToFile(MethodBase.GetCurrentMethod().Name, MethodBase.GetCurrentMethod().DeclaringType.Name);
            }

        }
    }
}