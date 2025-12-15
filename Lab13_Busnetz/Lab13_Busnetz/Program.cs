using Lab13_Busnetz.model;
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
            String text = File.ReadAllText("Busnetz.json");
            Busnetz b = JsonSerializer.Deserialize<Busnetz>(text);

            Console.WriteLine(b);

        }
    }
}
