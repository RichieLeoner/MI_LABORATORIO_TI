using System;

// ===============================
// CLASE = MOLDE
// ===============================
class Persona
{
    // VARIABLES DEL OBJETO
    public string Nombre;
    public int Edad;

    // MÉTODO
    public void Mostrar()
    {
        Console.WriteLine("Nombre: " + Nombre);
        Console.WriteLine("Edad: " + Edad);
    }
}

// ===============================
// PROGRAMA PRINCIPAL
// ===============================
class Program
{
    static void Main()
    {
        // CREAR OBJETO
        Persona p = new Persona();

        // GUARDAR DATOS
        p.Nombre = "Juan";
        p.Edad = 25;

        // MOSTRAR DATOS
        p.Mostrar();
    }
}