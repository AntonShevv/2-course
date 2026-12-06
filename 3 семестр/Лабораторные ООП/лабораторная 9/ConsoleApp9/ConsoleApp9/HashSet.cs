using System;
using System.Collections.Generic;

namespace ConsoleApp9
{
    internal class Set<T> : IList<T>
    {
        private HashSet<T> values;

        public Set()
        {
            values = new HashSet<T>();
        }

        public void Add(T item)
        {
            if (values.Add(item))
                Console.WriteLine("Элемент добавлен.");
            else
                Console.WriteLine("Элемент уже существует.");
        }

        public void Clear()
        {
            values.Clear();
            Console.WriteLine("Коллекция очищена.");
        }

        public bool Contains(T item)
        {
            return values.Contains(item);
        }

        public void CopyTo(T[] array, int arrayIndex)
        {
            values.CopyTo(array, arrayIndex);
        }

        public bool Remove(T item)
        {
            if (values.Remove(item))
            {
                Console.WriteLine("Элемент удалён.");
                return true;
            }
            else
            {
                Console.WriteLine("Элемент не найден.");
                return false;
            }
        }

        public IEnumerator<T> GetEnumerator()
        {
            return values.GetEnumerator();
        }



        public void RemoveAt(Set<T> set, int startIndex, int count)
        {
            var itemsToRemove = new List<T>(set.values);
            if (startIndex < 0 || startIndex + count > itemsToRemove.Count)
            {
                Console.WriteLine("Неверный диапазон для удаления.");
                return;
            }

            for (int i = 0; i < count; i++)
            {
                set.Remove(itemsToRemove[startIndex]);
            }
        }
        public int IndexOf(T item)
        {
            throw new NotImplementedException();
        }

        public void Insert(int index, T item)
        {
            throw new NotImplementedException();
        }
        public override string ToString()
        {
            return $"Коллекция содержит {values.Count} элементов.";
        }
    }
}
