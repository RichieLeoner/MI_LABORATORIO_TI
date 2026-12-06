
using System;

// ==========================================
// PROGRAMA 15: HERENCIA JERÁRQUICA
// ==========================================

class Empleado
{
    public string Nombre { get; set; }

    public void MostrarNombre()
    {
        Console.WriteLine($"Empleado: {Nombre}");
    }
}

// Primera clase derivada.
class Programador : Empleado
{
    public void Programar()
    {
        Console.WriteLine($"{Nombre} está programando.");
    }
}

// Segunda clase derivada.
class Diseñador : Empleado
{
    public void Diseñar()
    {
        Console.WriteLine($"{Nombre} está diseñando.");
    }
}

class Program
{
    static void Main()
    {
        Programador programador = new Programador();
        programador.Nombre = "Carlos";

        Diseñador diseñador = new Diseñador();
        diseñador.Nombre = "Ana";

        programador.MostrarNombre();
        programador.Programar();

        diseñador.MostrarNombre();
        diseñador.Diseñar();
    }
}
