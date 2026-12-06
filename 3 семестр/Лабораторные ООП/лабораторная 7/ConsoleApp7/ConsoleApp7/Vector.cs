using ConsoleApp7;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.Intrinsics;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ConsoleApp7
{
    internal class Vector<T> : IOperations<T> where T : new()
    {
        public List<T> Data { get; set; }

        public Production Production_ { get; set; }

        public Vector()
        {
            Data = new List<T>();
            Production_ = new Production(0, "По умолчанию");
        }

        public Vector(int productionId, string productionName) : this()
        {
            Production_ = new Production(productionId, productionName);
        }

        public override bool Equals(object? obj)
        {
            if (obj == null || GetType() != obj.GetType())
            {
                return false;
            }

            Vector<T> other = (Vector<T>)obj;

            if (Data.Count != other.Data.Count)
            {
                return false;
            }

            for (int i = 0; i < Data.Count; i++)
            {
                if (!Data[i].Equals(other.Data[i]))
                {
                    return false;
                }
            }

            return true;
        }

        public override int GetHashCode()
        {
            int hashCode = 0;
            foreach (T item in Data)
            {
                hashCode ^= item.GetHashCode();
            }
            return hashCode;
        }

        public bool Add(T obj)
        {
            try
            {
                if (obj == null)
                {
                    throw new NullReferenceException();
                }

                Data.Add(obj);
                return true;

            }
            catch (NullReferenceException ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
            finally
            {
                Console.WriteLine("Окончание добавления");
            }


        }

        public bool Remove(T obj)
        {
            try
            {
                if (obj == null)
                {
                    throw new ArgumentNullException();
                }
                if (!Data.Contains(obj))
                {
                    throw new InvalidDataException();
                }

                return Data.Remove(obj);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
            finally
            {
                Console.WriteLine("Окончено удаление");
            }
        }
        public void View()
        {
            foreach (var item in Data)
            {
                Console.WriteLine(item);
            }
        }

        public T Find(Predicate<T> match)
        {
            try
            {
                return Data.Find(match);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при поиске {ex.Message}");
                return default;
            }
        }

        public void WriteToJSON(string filePath = "vector.json")
        {
            try
            {
                using StreamWriter streamWriter = new StreamWriter(filePath);
                var jsonString = JsonSerializer.Serialize(Data);
                streamWriter.WriteLine(jsonString);
                Console.WriteLine("Данные успешно сохранены в JSON файл.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при записи в JSON файл: {ex.Message}");
            }
        }
        public void ReadFromJSON(string filePath = "vector.json")
        {
            try
            {
                using StreamReader streamReader = new StreamReader(filePath);
                var jsonString = streamReader.ReadToEnd();
                Data = JsonSerializer.Deserialize<List<T>>(jsonString) ?? new List<T>();
                Console.WriteLine("Данные успешно загружены из JSON файла.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при чтении из JSON файла: {ex.Message}");
            }
        }

        public static Vector<T> operator +(Vector<T> v1, Vector<T> v2)
        {
            if (v1.Data.Count != v2.Data.Count)
            {
                Console.WriteLine("Векторы должны быть одинаковой длины");
                return null;
            }

            Vector<T> result = new Vector<T>();

            for (int i = 0; i < v1.Data.Count; i++)
            {
                dynamic a = v1.Data[i];
                dynamic b = v2.Data[i];
                result.Data.Add(a + b);
            }

            return result;
        }

        public static Vector<T> operator -(Vector<T> v1, Vector<T> v2)
        {
            if (v1.Data.Count != v2.Data.Count)
            {
                Console.WriteLine("Векторы должны быть одинаковой длины");
                return null;
            }

            Vector  <T> result = new Vector<T>();

            for (int i = 0; i < v1.Data.Count; i++)
            {
                dynamic a = v1.Data[i];
                dynamic b = v2.Data[i];
                result.Data.Add(a - b);
            }

            return result;
        }

        public static bool operator >(Vector<T> v1, Vector<T> v2)
        {
            if (v1.Data.Count != v2.Data.Count)
            {
                Console.WriteLine("Векторы должны быть одинаковой длины");
                return false;
            }

            for (int i = 0; i < v1.Data.Count; ++i)
            {
                dynamic a = v1.Data[i];
                dynamic b = v2.Data[i];
                if (a <= b)
                {
                    return false;
                }
            }

            return true;
        }

        public static bool operator <(Vector<T> v1, Vector<T> v2)
        {
            if (v1.Data.Count != v2.Data.Count)
            {
                Console.WriteLine("Векторы должны быть одинаковой длины");
                return false;
            }

            for (int i = 0; i < v1.Data.Count; ++i)
            {
                dynamic a = v1.Data[i];
                dynamic b = v2.Data[i];
                if (a >= b)
                {
                    return false;
                }
            }

            return true;
        }

        public static bool operator ==(Vector<T> v1, Vector<T> v2)
        {
            return v1.Equals(v2);
        }

        public static bool operator !=(Vector<T> v1, Vector <T> v2)
        {
            return !(v1 == v2);
        }

        public static bool operator true(Vector<T> v1)
        {
            return v1.Data.Count() > 0;
        }


        public static bool operator false(Vector<T> v1)
        {
            return v1.Data.Count() == 0;
        }


        internal class Developer
        {
            internal string FullName { get; set; }
            internal int Id { get; set; }
            internal string Department { get; set; }
            internal Developer(string fullName, int id, string department)
            {
                FullName = fullName;
                Id = id;
                Department = department;
            }
        }
    }
}
internal class Production
{
    internal int Id { get; set; }
    internal string Name { get; set; }
    internal Production(int id, string name)
    {
        Id = id;
        Name = name;
    }
}
