using System;
using System.Drawing;
using System.Text.Json;
using System.Runtime.Serialization.Formatters.Binary;
using System.Xml;
using System.Xml.Serialization;
using System.Runtime.Serialization.Formatters.Soap;
using System.Xml.Linq;


namespace ConsoleApp13
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Captain capt1 = new Captain("Dima", 29);
            Captain capt2 = new Captain("Anton", 32);
            Captain capt3 = new Captain("Sasha", 35);
            Captain capt4 = new Captain("Vadim", 36);
            Boat boat = new Boat(
                speed: 100,
                weight: 100,
                boatType: "ds"
                );
            
            SerializerJSON<Captain> serializerJSON = new SerializerJSON<Captain>();
            serializerJSON.Serializer("captain1.json", capt1);
            serializerJSON.Deserializer("captain1.json");

            SerializerXML<Captain> serializerXML = new SerializerXML<Captain>();
            serializerXML.Serializer("captain1.xml", capt1);
            serializerXML.Deserializer("captain1.xml");

            SerializerXML<Boat> serializerXML2 = new SerializerXML<Boat>();
            serializerXML2.Serializer("boat.xml", boat);
            serializerXML2.Deserializer("boat.xml");

            SerializerSOAP<Captain> serializerSoap = new SerializerSOAP<Captain>();
            serializerSoap.Serializer("captain1.soap", capt1);
            serializerSoap.Deserializer("captain1.soap");

            Captain[] captains =
            {
                new Captain { Name = "John", Age = 45 },
                new Captain { Name = "Anna", Age = 38 },
                new Captain { Name = "Mark", Age = 50 },
                new Captain { Name = "Sophia", Age = 30 }
            };



            XmlSerializer captainSerializer = new XmlSerializer(typeof(Captain[]));
            string captainFile = "captains.xml";

             using (FileStream fs = new FileStream(captainFile, FileMode.Create))
             {
                 captainSerializer.Serialize(fs, captains);
                 Console.WriteLine("Объекты Captain сериализованы в captains.xml");
             }

             using (FileStream fs = new FileStream(captainFile, FileMode.Open))
             {
                 Captain[] deserializedCaptains = (Captain[])captainSerializer.Deserialize(fs);
                 Console.WriteLine("Объекты Captain десериализованы:");
                 foreach (var captain in deserializedCaptains)
                 {
                     Console.WriteLine(captain);
                 }
             }

            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.Load("captains.xml");
            XmlElement root = xmlDoc.DocumentElement;

            Console.WriteLine("\nВывод XML элементов с использованием XPath:");
            XmlNodeList? nameNodes = root?.SelectNodes("//Name");
            if (nameNodes != null)
            {
                foreach (XmlNode nameNode in nameNodes)
                {
                    Console.WriteLine($"Имя: {nameNode.InnerText}");
                }
            }

            XmlNodeList? ageNodes = root?.SelectNodes("//Age");
            if (ageNodes != null)
            {
                foreach (XmlNode ageNode in ageNodes)
                {
                    Console.WriteLine($"Вовзраст: {ageNode.InnerText}");
                }
            }

            var newXml = new XDocument(
                new XElement("Ships",
                    new XElement("Ship",
                        new XElement("Name", "Black Pearl"),
                        new XElement("Weight", 50000)
                    ),
                    new XElement("Ship",
                        new XElement("Name", "Flying Dutchman"),
                        new XElement("Weight", 75000)
                    )
                )
            );
            string shipFile = "ships.xml";
            newXml.Save(shipFile);
            Console.WriteLine("\nНовый XML документ создан в ships.xml");

            var shipsDoc = XDocument.Load(shipFile);

            Console.WriteLine("\nСписок кораблей из XML-документа:");
            var shipNames = shipsDoc.Descendants("Ship")
                                    .Select(ship => ship.Element("Name")?.Value);

            foreach (var name in shipNames)
            {
                Console.WriteLine(name);
            }

            Console.WriteLine("\nКорабли с весом больше 60000:");
            var heavyShips = shipsDoc.Descendants("Ship")
                                     .Where(ship => (double.TryParse(ship.Element("Weight")?.Value, out var weight) && weight > 60000))
                                     .Select(ship => ship.Element("Name")?.Value);

            foreach (var heavyShip in heavyShips)
            {
                Console.WriteLine(heavyShip);
            }

        }
    }
}