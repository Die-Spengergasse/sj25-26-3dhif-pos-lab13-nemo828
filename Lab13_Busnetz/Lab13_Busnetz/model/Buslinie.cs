using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Lab13_Busnetz.model
{
    public class Buslinie
    {
        [JsonPropertyName("LinienNummer")]
        public string LinienNummer { get; set; }
        
        public string Fahrer { get; set; }
        [JsonPropertyName("Haltestellen")]
        public List<Bushaltestelle> bushaltestellen { get; set; }


        public Buslinie(string _LinienNummer, string _Fahrer)
        {
            bushaltestellen = new List<Bushaltestelle>();
            LinienNummer = _LinienNummer;
            Fahrer = _Fahrer;


        }
        public void AddHaltestelle(Bushaltestelle _Bushaltestelle)
        {
            if (bushaltestellen.Contains(_Bushaltestelle))
            {
                throw new Exception("HAltestelle schon in der Liste.");
            }
            bushaltestellen.Add(_Bushaltestelle);
        }
    }
}
