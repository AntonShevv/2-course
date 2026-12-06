using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;

namespace ConsoleApp14
{
    internal class Program
    {
        static string name_file = "oddAndEven.txt";
        static Mutex mutex = new();

        static void Main(string[] args)
        {
            var allProcesses = Process.GetProcesses();

            foreach (var process in allProcesses)
            {
                try
                {
                    Console.WriteLine($"Id: {process.Id}, имя: {process.ProcessName}, приоритет: {process.BasePriority}, " +
                                      $"время запуска: {process.StartTime}, текущее состояние: {process.Responding}, " +
                                      $"времени использовал процессор: {process.TotalProcessorTime}");
                }
                catch (UnauthorizedAccessException)
                {
                    Console.WriteLine($"Ошибка доступа к процессу: {process.ProcessName}");
                }
                catch (Exception e)
                {
                    Console.WriteLine($"Ошибка получения информации о процессе {process.ProcessName}: {e.Message}");
                }
            }

            Console.WriteLine($"Общие процессы: {allProcesses.Length}");

            AppDomain domain = AppDomain.CurrentDomain;
            Console.WriteLine($"Имя сборки: {domain.FriendlyName}");
            Console.WriteLine($"Base Directory: {domain.BaseDirectory}");
            Console.WriteLine("Загруженные сборки:");
            /*AppDomain newDomain = AppDomain.CreateDomain("New Domain");
            newDomain.Load(Assembly.GetExecutingAssembly().FullName);
            AppDomain.Unload(newDomain);                              */
            foreach (var asm in domain.GetAssemblies())
            {
                Console.WriteLine(asm.GetName().Name);
            }

            Thread primeThread = new Thread(() => PrintPrimesToFile("prime.txt", 20));
            primeThread.Start();
            Console.WriteLine($"Имя: {primeThread.Name}, Приоритет: {primeThread.Priority}, ID: {primeThread.ManagedThreadId}, Статус: {(primeThread.IsAlive ? "Работает" : "Завершён")}");
            primeThread.Join();

            int n = 10;

            var first = new Thread(() => OddNumbers(n))
            { 
                Priority = ThreadPriority.Highest
            };
            var two = new Thread(() => EvenNumbers(n))
            {
                Priority = ThreadPriority.Lowest
            };

            first.Start();
            two.Start();
            FirstlyEvenSecondlyOdd();
            ShowOneByOne();
            first.Join();
            two.Join();
            Console.WriteLine();
            Console.WriteLine("Работа потоков завершена.");

            using (Timer timer = new Timer(state =>
            {
                Console.WriteLine($"Текущее время: {DateTime.Now}");
            }, null, 0, 1000))
            {
                Console.WriteLine("Нажмите любую клавишу чтобы выйти");
                Console.ReadKey();
            }
        }

        static void PrintPrimesToFile(string filePath, int n)
        {
            using (var writer = new StreamWriter(filePath))
            {
                for (int i = 1; i <= n; i++)
                {
                    if (IsPrime(i))
                    {
                        Console.WriteLine(i);
                        writer.WriteLine(i);
                    }
                    Thread.Sleep(500);
                }
            }
            Console.WriteLine("Простые числа записаны в файл.");
        }

        static bool IsPrime(int num)
        {
            if (num < 2) return false;
            for (int i = 2; i <= Math.Sqrt(num); i++)
            {
                if (num % i == 0) return false;
            }
            return true;
        }

        private static void ShowOneByOne()
        {
            var evenEvent = new AutoResetEvent(true);
            var oddEvent = new AutoResetEvent(false);

            var even = new Thread(() =>
            {
                for (var i = 0; i < 10; i += 2)
                {
                    evenEvent.WaitOne();
                    Console.WriteLine(i);
                    oddEvent.Set();
                }
            });

            var odd = new Thread(() =>
            {
                for (var i = 1; i < 10; i += 2)
                {
                    oddEvent.WaitOne();
                    Console.WriteLine(i);
                    evenEvent.Set();
                }
            });

            even.Start();
            odd.Start();
            even.Join();
            odd.Join();
        }

        private static void FirstlyEvenSecondlyOdd()
        {
            var lockObject = new object();
    
            var even = new Thread(() =>
            {
                lock (lockObject)
                {
                    for (var i = 0; i < 10; i += 2)
                    {
                        Console.WriteLine(i);
                    }
                }
            });

            var odd = new Thread(() =>
            {
                lock (lockObject)
                {
                    for (var i = 1; i < 10; i += 2)
                    {
                        Console.WriteLine(i);
                    }
                }
            });

            even.Start();
            odd.Start();
            even.Join();
            odd.Join();
        }

        public static void OddNumbers(int n)
        {
            string txt = string.Empty;
            for (int i = 1; i < n; i += 2)
            {
                Thread.Sleep(500);
                txt += i + " ";
                Console.WriteLine(i);
            }

            txt += "\n";
            lock (name_file)
            {
                File.AppendAllText(name_file, txt);
            }
        }

        public static void EvenNumbers(int n)
        {
            string txt = string.Empty;
            for (int i = 0; i < n; i += 2)
            {
                Thread.Sleep(700);
                txt += i + " ";
                Console.WriteLine(i);
            }

            txt += "\n";
            lock (name_file)
            {
                File.AppendAllText(name_file, txt);
            }
        }

        public static void ReadFile()
        {
            var fileContent = File.ReadAllText(name_file);
            Console.WriteLine(fileContent);
        }
    }
}
