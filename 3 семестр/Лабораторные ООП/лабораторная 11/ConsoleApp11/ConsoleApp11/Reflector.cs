using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;

namespace ConsoleApp11
{
    public static class Reflector
    {
        private const string FilePath = @"Reflector.txt";
        private static void WriteToFile(IEnumerable<string> lines)
        {
            using (var streamWriter = new StreamWriter(FilePath, true))
            {
                foreach (var line in lines)
                {
                    streamWriter.WriteLine(line);
                }
                streamWriter.WriteLine();
            }
        }
        public static void WriteAssemblyName(string className)
        { 
            Type? type = Type.GetType(className);

            string? assemblyName = type.Assembly.FullName;

            var result = new List<string>
            {
                $"Имя класса: {type.Name}. Имя сборки: {assemblyName}"
            };

            WriteToFile(result);
        }

        public static void CheckConstructors(string className)
        {
            Type? type = Type.GetType(className);
            var constructors = type.GetConstructors(BindingFlags.Public | BindingFlags.Instance);
            var result = new List<string>
            {
                constructors.Any() 
                ? "Есть публичные конструкторы."
                : "Нет публичных конструкторов."
            };

            WriteToFile(result);
        }

        public static IEnumerable<string> WritePublicMethods(string className)
        {
            Type? type = Type.GetType(className);
            var methods = type.GetMethods(BindingFlags.Public | BindingFlags.Instance);
            var result = new List<string>
            {
                $"Публичные методы класса {type.Name}:"
            };

            result.AddRange(methods
            .Select(m => m.ToString()));
            WriteToFile(result);
            return result;
        }

        public static IEnumerable<string> WriteFieldsAndProperties(string className)
        {
            Type? type = Type.GetType(className);
            var fields = type.GetFields(BindingFlags.Public | BindingFlags.Instance | BindingFlags.NonPublic);
            var properties = type.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.NonPublic);
            var result = new List<string>
            {
                $"Поля и свойства класса {type.Name}:",
                "Поля:"
            };

            result.AddRange(fields.Select(f => f.ToString()));
            result.Add("Свойства:");
            result.AddRange(properties.Select(p => p.ToString()));

            WriteToFile(result);
            return result;
        }

        public static IEnumerable<string> WriteInterfaces(string className)
        {
            Type? type = Type.GetType(className);
            var interfaces = type.GetInterfaces();
            var result = new List<string>
            {
                $"Интерфейсы, реализованные классом {type.Name}:"
            };

            result.AddRange(interfaces.Select(i => i.ToString()));
            WriteToFile(result);
            return result;
        }

        public static void WriteMethodsWithParameter(string className, string parameterName)
        {
            Type? type = Type.GetType(className);

            var methods = type.GetMethods(BindingFlags.Public | BindingFlags.Instance)
                .Where(m => m.GetParameters().Any(p => p.Name == parameterName));

            var result = new List<string>
            {
                $"Методы класса {type.Name} с параметром '{parameterName}':"
            };

            result.AddRange(!methods.Any()
                 ? new[] { "Методы с заданным параметром отсутствуют." } 
                 : methods.Select(m => m.ToString()));

            WriteToFile(result);
        }

        public static void Invoke(string className, string methodName)
        {
            try
            {
                object obj = Activator.CreateInstance(Type.GetType(className));
                var method = Type.GetType(className).GetMethod(methodName);

                List<string> lines = File.ReadAllLines(@"invoke.txt").ToList();
                List<object> parameters = new List<object>();

                foreach (var param in method.GetParameters())
                {
                    string paramType = param.ParameterType.FullName;

                    if (paramType == "System.Int32")
                    {
                        parameters.Add(new Random().Next(1, 100)); 
                    }
                    else if (paramType == "System.String")
                    {
                        parameters.Add(lines[new Random().Next(0, lines.Count)]); 
                    }
                    else if (paramType == "System.Double")
                    {
                        parameters.Add(new Random().NextDouble() * 100);
                    }
                    else
                    {
                        parameters.Add(null); 
                    }
                }
                method.Invoke(obj, parameters.ToArray());
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }

        public static T Create<T>() where T : new() => new T();

    }
}
