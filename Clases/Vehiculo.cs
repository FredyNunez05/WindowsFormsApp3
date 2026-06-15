using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    public class Vehiculo
    {
        public string placa;

        public Vehiculo(string p)
        {
            placa = p;
        }

        public override string ToString()
        {
            return $"[Placa: {placa}]";
        }
    }
}
