using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaVehiculos
{
    public class Pasola : Vehiculo
    {
        public bool TieneLlaves { get; set; }

        public Pasola(string marca, string modelo, bool llaves)
            : base(marca, modelo)
        {
            TieneLlaves = llaves;
        }

        public override void MostrarInfo()
        {
            Console.WriteLine($"Pasola: {Marca}, {Modelo}.");
            Console.WriteLine($"Llaves: {(TieneLlaves ? "Si" : "No")} ");
        }
    }
}
