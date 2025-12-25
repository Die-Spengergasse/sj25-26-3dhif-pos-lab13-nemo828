using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab13_Busnetz.model
{
    public class Busnetz
    {
        public List<Buslinien> Buslinien { get; set; }
        public Busnetz() { 

            Buslinien = new List<Buslinien>();
        }
        public void AddLinien(Buslinien linie)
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
                foreach(var b in buslinie.Haltestellen)
                {
                    sb.Append("Name Haltestelle : " + b.Name);
                    sb.Append(",");
                    sb.Append("Zeit: " + b.Zeit);
                }

            }
            return sb.ToString();
        }
        public List<Haltestellen> getHalteStellteVonFahrer(string _name)
        {
            return Buslinien.Where(x => x.Fahrer == _name).SelectMany(buslinie => buslinie.Haltestellen)
         .ToList();


        }
    }
}
