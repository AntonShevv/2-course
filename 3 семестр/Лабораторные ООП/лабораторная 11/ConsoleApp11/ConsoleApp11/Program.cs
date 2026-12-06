using ConsoleApp11;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;
using ConsoleApp4;

namespace ConsoleApp11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Reflector.WriteAssemblyName("ConsoleApp11.Captain");
            Reflector.CheckConstructors("ConsoleApp11.Captain");
            Reflector.WritePublicMethods("ConsoleApp11.Captain");
            Reflector.WriteFieldsAndProperties("ConsoleApp11.Captain");
            Reflector.WriteInterfaces("ConsoleApp11.Captain");
            Reflector.WriteMethodsWithParameter("ConsoleApp11.Captain", "age");
          

            Reflector.WriteAssemblyName("ConsoleApp4.Ship");
            Reflector.CheckConstructors("ConsoleApp4.Ship");
            Reflector.WritePublicMethods("ConsoleApp4.Ship");
            Reflector.WriteFieldsAndProperties("ConsoleApp4.Ship");
            Reflector.WriteInterfaces("ConsoleApp4.Ship");
            Reflector.WriteMethodsWithParameter("ConsoleApp4.Ship", "Obj");
            Reflector.Invoke("ConsoleApp4.Ship", "InvokePower");

            Reflector.WriteAssemblyName("System.Object");
            Reflector.CheckConstructors("System.Object");
            Reflector.WritePublicMethods("System.Object");
            Reflector.WriteFieldsAndProperties("System.Object");
            Reflector.WriteInterfaces("System.Object");
       
            Console.WriteLine(Reflector.Create<Captain>());

        }
    }
}