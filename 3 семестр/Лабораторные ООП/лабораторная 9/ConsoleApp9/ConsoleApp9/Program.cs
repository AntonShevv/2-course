using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;

namespace ConsoleApp9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Первая коллекция");

            Plant plant1 = new Plant("Роза", 50, "Цветок", false);
            Plant plant2 = new Plant("Тюльпан", 100, "Цветок", true);
            Plant plant3 = new Plant("Кувшинка", 150, "Водное растение", false);
            Plant plant4 = new Plant("Сосна", 200, "Дерево", true);

            Set<Plant> plants = new Set<Plant>();
            plants.Add(plant1);
            plants.Add(plant2);
            plants.Add(plant3);
            plants.Add(plant4);

            foreach (Plant plant in plants)
            {
                Console.WriteLine(plant);
            }

            Console.WriteLine("\nУдаление двух элементов из первой коллекции:");
            plants.Remove(plant1);
            plants.Remove(plant2);

            foreach (Plant plant in plants)
            {
                Console.WriteLine(plant);
            }


            Set<int> numbers = new Set<int>();
            numbers.Add(1);
            numbers.Add(2);
            numbers.Add(2);
            numbers.Add(3);
            numbers.Add(4);
            numbers.Add(5);
            numbers.Add(6);
            Console.WriteLine("Исходная коллекция");

            foreach(int i in numbers)
            {
                Console.WriteLine(i);
            }

            int n = 2;
            numbers.RemoveAt(numbers, 1, n);

            foreach (int i in numbers)
            {
                Console.WriteLine(i);
            }

            Queue<Plant> queue = new Queue<Plant>();
            foreach (Plant plant in plants)
            {
                queue.Enqueue(plant);
            }

            Console.WriteLine("\nВторая коллекция");
            foreach (Plant plant in queue)
            {
                Console.WriteLine(plant);
            }

            Console.WriteLine("\nНаблюдаемая коллекция");
            ObservableCollection<Plant> observablePlants = new ObservableCollection<Plant>();
            observablePlants.CollectionChanged += Plants_CollectionChange;

            observablePlants.Add(plant1);
            observablePlants.Add(plant2);
            observablePlants.Add(plant3);
            observablePlants.Remove(plant1);
            observablePlants.Remove(plant2);

            Console.WriteLine("\nСодержимое");
            foreach (var plant in observablePlants)
            {
                Console.WriteLine(plant);
            }
        }

        public static void Plants_CollectionChange(object? sender, NotifyCollectionChangedEventArgs e)
        {
            switch (e.Action)
            {
                case NotifyCollectionChangedAction.Add:
                    Console.WriteLine($"Добавлен объект: {e.NewItems[0]}");
                    break;
                case NotifyCollectionChangedAction.Remove:
                    Console.WriteLine($"Удален объект: {e.OldItems[0]}");
                    break;
            }
        }
    }
}
