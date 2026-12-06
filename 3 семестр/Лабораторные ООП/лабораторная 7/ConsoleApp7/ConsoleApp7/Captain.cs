using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp7
{
    internal class Captain
    {
        public string Name { get; set; }
        public int Age { get; set; }

        public Captain() { }

        public Captain(string name, int age)
        {
            Name = name;
            Age = age;
        }

        public override string ToString()
        {
            return $"Капитан: {Name}, Возраст = {Age}";
        }

    }
}
