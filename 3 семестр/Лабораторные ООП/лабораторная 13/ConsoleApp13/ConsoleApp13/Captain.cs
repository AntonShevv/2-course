using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp13
{
    [Serializable]
    public class Captain
    {
        public string Name { get; set; }
        [NonSerialized]
        public int Age;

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
