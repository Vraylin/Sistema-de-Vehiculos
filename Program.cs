using SistemaVehiculos;
using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        
        Vehiculo carro = new Carro("Honada", "CR-V", 4);
        Vehiculo pasola = new Pasola("Honda Today", "F 50cc", true);

        Propietario_Vehiculo propietario = new Propietario_Vehiculo();
        propietario.Nombre = "Vraylin Abreu Rosario";
        propietario.Edad = 18;

        Console.WriteLine("**********************************");
        Console.WriteLine("*****INFORMACION DEL VEHICULO*****");
        Console.WriteLine("**********************************");
        Console.WriteLine("");
        propietario.MostrarPropietario();

        carro.MostrarInfo();
        pasola.MostrarInfo();

        Console.ReadLine();

    }
}
