
using System;

// ==========================================
// PROGRAMA 1: CLASE Y ATRIBUTOS
// ==========================================

// Una clase es un molde para crear objetos.
// Los atributos representan los datos del objeto.

class Persona
{
    public string Nombre;
    public int Edad;
}

class Program
{
    static void Main()
    {
        // Crear un objeto utilizando la clase Persona.
        Persona persona1 = new Persona();

        // Asignar valores a sus atributos.
        persona1.Nombre = "Carlos";
        persona1.Edad = 25;

        // Mostrar los datos almacenados.
        Console.WriteLine("INFORMACIÓN DE LA PERSONA");
        Console.WriteLine($"Nombre: {persona1.Nombre}");
        Console.WriteLine($"Edad: {persona1.Edad}");
    }
}
