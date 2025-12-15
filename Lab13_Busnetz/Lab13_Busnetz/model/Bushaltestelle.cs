using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab13_Busnetz.model
{
    public class Bushaltestelle
    {
        public string Name {  get; set; }
        public String Zeit { get; set; }

        public Bushaltestelle(string _name, String _zeit)
        {
            Name = _name;
            Zeit = _zeit;
        }


    }
}
