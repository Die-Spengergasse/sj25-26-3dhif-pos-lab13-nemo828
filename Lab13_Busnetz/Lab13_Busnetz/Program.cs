using Lab13_Busnetz.model;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace Lab13_Busnetz
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            string text = File.ReadAllText("Busnetz.json");
            Busnetz busnetz = JsonSerializer.Deserialize<Busnetz>(text);

            Busnetz busnetzt2 = CreateNewBusnetz();
            string erg = JsonSerializer.Serialize(busnetzt2);
            Console.WriteLine(erg);
            File.WriteAllText("BusnetztNeu.json",erg);

        }
        static Busnetz CreateNewBusnetz()
        {
            var busnetz = new Busnetz();

            var linie23 = new Buslinien("23", "Herr Schmidt");
            linie23.AddHaltestelle(new Haltestellen("Stadtpark", "07:30"));
            linie23.AddHaltestelle(new Haltestellen("Einkaufszentrum", "07:40"));
            linie23.AddHaltestelle(new Haltestellen("Universität", "07:55"));

            var linie17 = new Buslinien("17", "Frau Weber");
            linie17.AddHaltestelle(new Haltestellen("Flughafen", "06:45"));
            linie17.AddHaltestelle(new Haltestellen("Hauptbahnhof", "07:15"));
            linie17.AddHaltestelle(new Haltestellen("Messe", "07:35"));
            linie17.AddHaltestelle(new Haltestellen("Industriegebiet", "08:00"));

            var linie9 = new Buslinien("9", "Herr Fischer");
            linie9.AddHaltestelle(new Haltestellen("Krankenhaus", "08:30"));
            linie9.AddHaltestelle(new Haltestellen("Rathaus", "08:45"));
            linie9.AddHaltestelle(new Haltestellen("Sportzentrum", "09:05"));
            linie9.AddHaltestelle(new Haltestellen("Schwimmbad", "09:20"));
            linie9.AddHaltestelle(new Haltestellen("Schule Ost", "09:35"));

            busnetz.AddLinien(linie23);
            busnetz.AddLinien(linie17);
            busnetz.AddLinien(linie9);

            return busnetz;
        }
    }
}

