using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Green_Economy
{
    public class Paese
    {
        public int ID { get; set; }
        public string Codice { get; set; }
        public string Nome { get; set; }
        public List<Location> Locations { get; set; } = new List<Location>();
        public override string ToString()
        {
            return $"Nome: {Nome}, codice: {Codice}, ID: {ID}";
        }
    }
}
