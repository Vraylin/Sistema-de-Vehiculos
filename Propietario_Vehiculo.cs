using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaVehiculos
{
    class Propietario_Vehiculo
    {
        private string nombre;
        private int edad;

        public string Nombre
        {
            get { return nombre; }
            set { nombre = value; }
        }

        public int Edad
        {
            get { return edad; }
            set
            {
                edad = value;
            }
        }

        public void MostrarPropietario()
        {
            Console.WriteLine($"Propietario: {Nombre}");

            if (Edad < 18)
                Console.WriteLine($"Edad: {Edad} (Menor de edad)");
            else
                Console.WriteLine($"Edad: {Edad}");
        }
    }
}
