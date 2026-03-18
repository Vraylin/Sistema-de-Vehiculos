using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaVehiculos
{
    class Carro : Vehiculo
    {

        public Carro(string marca, string modelo, int v)
            : base(marca, modelo)
        {
        }

        public override void MostrarInfo()
        {
            Console.WriteLine($"Carro: {Marca}, {Modelo}.");
        }
    }
}
