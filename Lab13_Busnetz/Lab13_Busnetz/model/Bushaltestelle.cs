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
        public DateTime Zeit { get; set; }

        public Bushaltestelle(string _name, DateTime _zeit)
        {
            Name = _name;
            Zeit = _zeit;
        }


    }
}
