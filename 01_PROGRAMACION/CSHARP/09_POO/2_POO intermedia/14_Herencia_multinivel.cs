
using System;

// ==========================================
// PROGRAMA 14: HERENCIA MULTINIVEL
// ==========================================

// Primer nivel.
class SerVivo
{
    public void Respirar()
    {
        Console.WriteLine("El ser vivo respira.");
    }
}

// Segundo nivel: hereda de SerVivo.
class Animal : SerVivo
{
    public void Moverse()
    {
        Console.WriteLine("El animal se mueve.");
    }
}

// Tercer nivel: hereda de Animal.
class Gato : Animal
{
    public void Maullar()
    {
        Console.WriteLine("El gato está maullando.");
    }
}

class Program
{
    static void Main()
    {
        Gato gato = new Gato();

        // Métodos heredados de dos niveles.
        gato.Respirar();
        gato.Moverse();

        // Método propio.
        gato.Maullar();
    }
}
