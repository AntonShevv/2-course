using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Newtonsoft.Json;

namespace WindowsFormsApp2
{
    [Serializable]
    public class Apartment
    {
        [JsonIgnore]
        public Guid Id { get; set; }

        [Required(ErrorMessage = "Метраж обязателен.")]
        [Range(10, 1000, ErrorMessage = "Метраж должен быть между 10 и 1000.")]
        public double SquareMeters { get; set; }

        [Required(ErrorMessage = "Количество комнат обязательно.")]
        [Range(1, 10, ErrorMessage = "Количество комнат должно быть между 1 и 10.")]
        public int RoomCount { get; set; }

        public List<string> Options { get; set; } = new List<string>();

        [Required(ErrorMessage = "Год постройки обязателен.")]
        [CustomValidation(typeof(Apartment), "ValidateYearBuilt")]
        public DateTime YearBuilt { get; set; }

        [Required(ErrorMessage = "Тип материала обязателен.")]
        [RegularExpression(@"^[a-zA-Zа-яА-Я\s]+$", ErrorMessage = "Тип материала должен содержать только буквы и пробелы.")]
        public string MaterialType { get; set; }

        [Required(ErrorMessage = "Этаж обязателен.")]
        [Range(1, 10, ErrorMessage = "Этаж должен быть между 1 и 10.")]
        public int Floor { get; set; }

        [Required(ErrorMessage = "Адрес обязателен.")]
        public Address Address { get; set; }

        public Apartment()
        {
            Id = Guid.NewGuid();
        }

        public Apartment(int squareMeters, int roomCount, DateTime yearBuilt, string materialType, int floor, Address address)
            : this()
        {
            SquareMeters = squareMeters;
            RoomCount = roomCount;
            YearBuilt = yearBuilt;
            MaterialType = materialType;
            Floor = floor;
            Address = address;
        }

        public override string ToString()
        {
            return $"Метраж = {SquareMeters}, \r\n" +
                   $"Количество комнат = {RoomCount}, \r\n" +
                   $"Год постройки = {YearBuilt.ToShortDateString()}, \r\n" +
                   $"Тип материала = {MaterialType}, \r\n" +
                   $"Этаж = {Floor}, \r\n" +
                   $"Выбранные комнаты = {string.Join(", ", Options)}\r\n\r\n" +
                   $"Адрес квартиры  {Address.ToString()}";
        }

        public static ValidationResult ValidateYearBuilt(DateTime yearBuilt, ValidationContext context)
        {
            if (yearBuilt < DateTime.Now)
            {
                return new ValidationResult("Год постройки не может быть в прошлом.");
            }
            return ValidationResult.Success;
        }
    }
}

