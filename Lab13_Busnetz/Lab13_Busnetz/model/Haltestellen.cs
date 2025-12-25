using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Lab13_Busnetz.model
{
    public class Haltestellen
    {
        public string Name {  get; set; }
        public string Zeit { get; set; }
        public Haltestellen()
        {
        }
        
        public Haltestellen(string _name, string _zeit)
        {
            Name = _name;
            Zeit = _zeit;
        }
        


    }
}
