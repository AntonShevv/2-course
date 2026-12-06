using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Newtonsoft.Json;

namespace WindowsFormsApp2
{
    [Serializable]
    public class Address
    {
        [Required(ErrorMessage = "Страна обязательна.")]
        [RegularExpression(@"^[a-zA-Zа-яА-Я\s]+$", ErrorMessage = "Страна должна содержать только буквы и пробелы.")]
        public string Country { get; set; }

        [Required(ErrorMessage = "Город обязателен.")]
        [RegularExpression(@"^[a-zA-Zа-яА-Я\s]+$", ErrorMessage = "Город должен содержать только буквы и пробелы.")]
        public string City { get; set; }

        [Required(ErrorMessage = "Район обязателен.")]
        [RegularExpression(@"^[a-zA-Zа-яА-Я\s]+$", ErrorMessage = "Район должен содержать только буквы и пробелы.")]
        public string District { get; set; }

        [Required(ErrorMessage = "Улица обязательна.")]
        [RegularExpression(@"^[a-zA-Zа-яА-Я\s]+$", ErrorMessage = "Улица должна содержать только буквы и пробелы.")]
        public string Street { get; set; }
        [Range(1, 100, ErrorMessage = "Дом должен быть между 1 и 100.")]
        [Required(ErrorMessage = "Дом обязателен.")]
        [RegularExpression(@"^\d+$", ErrorMessage = "Дом должен содержать только цифры.")]
        public string House { get; set; }
        [Required(ErrorMessage = "Корпус обязателен.")]
        [RegularExpression(@"^[a-zA-Zа-яА-Я\s]*$", ErrorMessage = "Корпус должен содержать только буквы и пробелы.")]
        public string Building { get; set; }
        [Range(1, 100, ErrorMessage = "Номер квартиры должен быть между 1 и 100.")]
        [Required(ErrorMessage = "Номер квартиры обязателен.")]
        [RegularExpression(@"^\d+$", ErrorMessage = "Номер квартиры должен содержать только цифры.")]
        public string ApartmentNumber { get; set; }

        public override string ToString()
        {
            return $"\r\nСтрана {Country}\r\nГород {City}\r\nРайон" +
                $" {District}\r\nУлица {Street}\r\nДом {House}\r\nКорпус {Building}\r\nкв. {ApartmentNumber}\r\n";
        }
    }
}

