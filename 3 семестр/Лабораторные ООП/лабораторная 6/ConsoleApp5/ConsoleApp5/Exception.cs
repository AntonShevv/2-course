using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp5
{
    public class CustomException : Exception
    {
        public CustomException(string message) : base(message) { }
    }
    public class InvalidSpeedException : CustomException
    {
        public InvalidSpeedException(string message) : base(message) { }
    }

    public class WeightOutOfRangeException : CustomException
    {
        public WeightOutOfRangeException(string message) : base(message) { }
    }

    public class CaptainAgeException : CustomException
    {
        public CaptainAgeException(string message) : base(message) { }
    }

}
