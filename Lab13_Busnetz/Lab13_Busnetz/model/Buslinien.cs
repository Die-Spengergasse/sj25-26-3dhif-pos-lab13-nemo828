using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Lab13_Busnetz.model
{
    public class Buslinien
    {
        [JsonPropertyName("LinienNummer")]
        public string LinienNummer { get; set; }
        
        public string Fahrer { get; set; }
        [JsonPropertyName("Haltestellen")]
        public List<Haltestellen> Haltestellen { get; set; }
        public Buslinien()
        {
            Haltestellen = new List<Haltestellen>();
        }

        public Buslinien(string _LinienNummer, string _Fahrer)
        {
            Haltestellen = new List<Haltestellen>();
            LinienNummer = _LinienNummer;
            Fahrer = _Fahrer;


        }
        public void AddHaltestelle(Haltestellen _Bushaltestelle)
        {
            if (Haltestellen.Contains(_Bushaltestelle))
            {
                throw new Exception("HAltestelle schon in der Liste.");
            }
            Haltestellen.Add(_Bushaltestelle);
        }
        
    }
}
