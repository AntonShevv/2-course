using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Collections.Generic;
using DAL003;

namespace DAL003
{
    public class Repository : IRepository
    {
        public static string JSONFileName { get; set; } = "Сelebrities.json"; 
        private readonly string filePath; 
        private readonly List<Celebrity> celebrities;

        public string BasePath => Path.GetDirectoryName(filePath); 

        public Repository(string filePath)
        {
            this.filePath = filePath;

            if (File.Exists(filePath))
            {
                string json = File.ReadAllText(filePath);
                celebrities = JsonSerializer.Deserialize<List<Celebrity>>(json) ?? new List<Celebrity>();
            }
            else
            {
                celebrities = new List<Celebrity>();
                Console.WriteLine($"Не найден файл {filePath}.");
            }
        }

        public Celebrity[] getAllCelebrities()
        {
            return celebrities
                .ToArray();
        }

        public Celebrity? getCelebrityById(int id)
        {
            return celebrities
                .FirstOrDefault(c => c.Id == id);
        }

        public Celebrity[] getCelebritiesBySurname(string surname)
        {
            return celebrities
                .Where(c => c.Surname.Equals(surname, StringComparison.OrdinalIgnoreCase))
                .ToArray();
        }

        public string? getPhotoPathById(int id)
        {
            var celebrity = getCelebrityById(id);
            return celebrity != null 
                ? Path.Combine(BasePath, celebrity.PhotoPath)
                : null;
        }

        public void Dispose()
        {
      
        }

        public static IRepository Create(string directory)
        {
            string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, directory, JSONFileName);

            if (!File.Exists(filePath))
            {
                Console.WriteLine($"Файл не найден: {filePath}");
                throw new FileNotFoundException("JSON file not found", filePath);
            }

            return new Repository(filePath); 
        }
    }
}
