using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Green_Economy
{
    public class Location
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public string Locality { get; set; }
        public List<Sensore> Sensori { get; set; } = new List<Sensore>();
    }
}
