
using System;

// ==========================================
// PROGRAMA 2: CREACIÓN DE OBJETOS
// ==========================================

class Vehiculo
{
    public string Marca;
    public string Modelo;
    public int Año;
}

class Program
{
    static void Main()
    {
        // Primer objeto.
        Vehiculo vehiculo1 = new Vehiculo();

        vehiculo1.Marca = "Toyota";
        vehiculo1.Modelo = "Corolla";
        vehiculo1.Año = 2022;

        // Segundo objeto.
        Vehiculo vehiculo2 = new Vehiculo();

        vehiculo2.Marca = "Honda";
        vehiculo2.Modelo = "Civic";
        vehiculo2.Año = 2024;

        // Mostrar el primer objeto.
        Console.WriteLine("VEHÍCULO 1");
        Console.WriteLine($"{vehiculo1.Marca} {vehiculo1.Modelo}");
        Console.WriteLine($"Año: {vehiculo1.Año}");

        // Mostrar el segundo objeto.
        Console.WriteLine("\nVEHÍCULO 2");
        Console.WriteLine($"{vehiculo2.Marca} {vehiculo2.Modelo}");
        Console.WriteLine($"Año: {vehiculo2.Año}");
    }
}
