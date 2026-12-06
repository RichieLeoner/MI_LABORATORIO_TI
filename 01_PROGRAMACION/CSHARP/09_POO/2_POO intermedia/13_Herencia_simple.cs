
using System;

// ==========================================
// PROGRAMA 13: HERENCIA SIMPLE
// ==========================================

// Clase base.
class Animal
{
    public string Nombre { get; set; }

    public void Comer()
    {
        Console.WriteLine($"{Nombre} está comiendo.");
    }
}

// Perro hereda de Animal.
class Perro : Animal
{
    public void Ladrar()
    {
        Console.WriteLine($"{Nombre} está ladrando.");
    }
}

class Program
{
    static void Main()
    {
        Perro perro = new Perro();

        perro.Nombre = "Max";

        // Método heredado.
        perro.Comer();

        // Método propio.
        perro.Ladrar();
    }
}
