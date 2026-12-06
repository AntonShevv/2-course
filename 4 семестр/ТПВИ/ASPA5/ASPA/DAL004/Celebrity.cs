using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace DAL004
{
    public class Repository : IRepository
    {
        public static string JSONFileName { get; set; } = "Celebrities.json";
        private readonly string filePath;
        private readonly List<Celebrity> celebrities;
        private bool _disposed = false;

        public string BasePath => Path.GetDirectoryName(filePath) ?? string.Empty;

        public Repository(string filePath)
        {
            this.filePath = filePath;
            Directory.CreateDirectory(Path.GetDirectoryName(filePath) ?? throw new DirectoryNotFoundException());

            if (File.Exists(filePath))
            {
                try
                {
                    string json = File.ReadAllText(filePath);
                    celebrities = JsonSerializer.Deserialize<List<Celebrity>>(json) ?? new List<Celebrity>();
                }
                catch (JsonException)
                {
                    celebrities = new List<Celebrity>();
                    Console.WriteLine($"Warning: Invalid JSON format in {filePath}. Creating new list.");
                }
            }
            else
            {
                celebrities = new List<Celebrity>();
                Console.WriteLine($"Warning: JSON file not found at {filePath}. Creating new list.");
            }
        }

        public Celebrity[] getAllCelebrities() => celebrities.ToArray();

        public Celebrity? getCelebrityById(int id) => celebrities.FirstOrDefault(c => c.Id == id);

        public Celebrity[] getCelebritiesBySurname(string Surname) =>
            celebrities.Where(c => c.Surname.Equals(Surname, StringComparison.OrdinalIgnoreCase)).ToArray();

        public string? getPhotoPathById(int id)
        {
            var celebrity = getCelebrityById(id);
            return celebrity?.PhotoPath != null ? Path.Combine(BasePath, celebrity.PhotoPath) : null;
        }

        public int? addCelebrity(Celebrity celebrity)
        {
            if (celebrity == null) return null;

            int newId;

            if (celebrity.Id != 0)
            {
                newId = celebrity.Id;
            }
            else
            {
                var existingIds = celebrities.Select(c => c.Id).OrderBy(id => id).ToList();
                newId = 1;

                foreach (var id in existingIds)
                {
                    if (id == newId)
                        newId++;
                    else
                        break;
                }
            }

            var newCelebrity = celebrity with { Id = newId };
            celebrities.Add(newCelebrity);
            return newId;
        }


        public bool delCelebrityById(int id)
        {
            var celebrity = getCelebrityById(id);
            return celebrity != null && celebrities.Remove(celebrity);
        }

        public int? updCelebrityById(int id, Celebrity updatedCelebrity)
        {
            if (updatedCelebrity == null) return null;

            var index = celebrities.FindIndex(c => c.Id == id);
            if (index == -1) return null;

            var updated = updatedCelebrity with { Id = id };

            celebrities[index] = updated;

            return id;
        }


        public int SaveChanges()
        {
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(celebrities, options);
                File.WriteAllText(filePath, json);
                return 1;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving changes: {ex.Message}");
                return 0;
            }
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    SaveChanges();
                }
                _disposed = true;
            }
        }

        public static IRepository Create(string directory)
        {
            if (string.IsNullOrWhiteSpace(directory))
                throw new ArgumentException("Directory cannot be empty", nameof(directory));

            string fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, directory);
            string filePath = Path.Combine(fullPath, JSONFileName);

            Directory.CreateDirectory(fullPath);
            return new Repository(filePath);
        }
    }
}