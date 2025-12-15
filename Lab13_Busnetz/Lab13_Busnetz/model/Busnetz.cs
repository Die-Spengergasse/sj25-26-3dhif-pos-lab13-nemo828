using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab13_Busnetz.model
{
    public class Busnetz
    {
        public List<Buslinie> Buslinien { get; set; }
        public Busnetz() { 

            Buslinien = new List<Buslinie>();
        }
        public void AddLinien(Buslinie linie)
        {
            if (Buslinien.Contains(linie))
            {
                throw new Exception("Schon Vorhanden.");
            }
            Buslinien.Add(linie);
        }
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            foreach (var buslinie in Buslinien)
            {
                sb.Append("LinienNummer : " +buslinie.LinienNummer);
                sb.Append(',');
                sb.Append("Fahrer : " + buslinie.Fahrer);
                foreach(var b in buslinie.bushaltestellen)
                {
                    sb.Append("Name Haltestelle : " + b.Name);
                    sb.Append(",");
                    sb.Append("Zeit: " + b.Zeit);
                }

            }
            return sb.ToString();
        }
    }
}
