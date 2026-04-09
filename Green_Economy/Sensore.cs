using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Green_Economy
{
    public class Sensore
    {
        public int ID { get; set; }
        public string Nome { get; set; }
        public ParametroAmbientale Parametro { get; set; }

        
        
        public override string ToString()
        {
            return $"Nome: {Nome}, ID: {ID}, nome del parametro: {Parametro.Nome}, ultimo valore: {Parametro.Valore} {Parametro.Unità}";
        }
    }
}
