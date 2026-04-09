using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Green_Economy
{
    public class ParametroAmbientale
    {
        public int ID { get; set; }
        public string Nome { get; set; }
        public string Unità { get; set; }
        public string Abbreviazione { get; set; }
        public double Valore { get; set; }
        public DateTime? Data { get; set; }
        public double Latitudine { get; set; }
        public double Longitudine { get; set; }

        public double Min { get; set; }
        public double Max { get; set; }
        public double Avg { get; set; }

        public override string ToString()
        {
            return $"Nome: {Nome}, Unità: {Unità}, Abbreviazione: {Abbreviazione}, Ultimo valore: {Valore} {Unità}, Data: {Data.ToString()}, Latitudine: {Latitudine}, Longitudine: {Longitudine}";
        }

    }

    

}
