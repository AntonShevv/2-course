using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp7
{
    internal interface IOperations<T> 
    {
        bool Add(T obj);
        bool Remove(T obj);
        void View();
        public T Find(Predicate<T> match);
    }
}
