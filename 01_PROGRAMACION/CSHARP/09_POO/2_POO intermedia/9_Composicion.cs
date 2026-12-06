
using System;

// ==========================================
// PROGRAMA 9: COMPOSICIÓN
// ==========================================

// Esta clase representa una parte del automóvil.
class Motor
{
    public string Tipo { get; set; }

    public void Encender()
    {
        Console.WriteLine($"Motor {Tipo} encendido.");
    }
}

// El automóvil contiene un objeto Motor.
class Automovil
{
    private Motor motor;

    public Automovil()
    {
        // El automóvil crea y administra su propio motor.
        motor = new Motor();
        motor.Tipo = "Gasolina";
    }

    public void Arrancar()
    {
        motor.Encender();
        Console.WriteLine("Automóvil en movimiento.");
    }
}

class Program
{
    static void Main()
    {
        Automovil auto = new Automovil();

        auto.Arrancar();
    }
}
