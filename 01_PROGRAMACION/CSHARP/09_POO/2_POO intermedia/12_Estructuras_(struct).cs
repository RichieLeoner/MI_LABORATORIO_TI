
using System;

// ==========================================
// PROGRAMA 12: STRUCT
// ==========================================

// Una estructura es un tipo de valor.
struct Coordenada
{
    public double X { get; set; }
    public double Y { get; set; }

    public Coordenada(double x, double y)
    {
        X = x;
        Y = y;
    }

    public void Mostrar()
    {
        Console.WriteLine($"X: {X}");
        Console.WriteLine($"Y: {Y}");
    }
}

class Program
{
    static void Main()
    {
        // Crear una variable de tipo Coordenada.
        Coordenada punto = new Coordenada(10, 20);

        punto.Mostrar();
    }
}
