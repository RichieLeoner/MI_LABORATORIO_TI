
using System;

// ==========================================
// PROGRAMA 6: PROPIEDADES GET Y SET
// ==========================================

class Empleado
{
    // get permite leer el valor.
    // set permite modificar el valor.

    public string Nombre { get; set; }

    public double Salario { get; set; }

    public void MostrarDatos()
    {
        Console.WriteLine($"Empleado: {Nombre}");
        Console.WriteLine($"Salario: RD$ {Salario}");
    }
}

class Program
{
    static void Main()
    {
        Empleado empleado = new Empleado();

        // Modificar las propiedades.
        empleado.Nombre = "Pedro";
        empleado.Salario = 35000;

        // Leer las propiedades.
        empleado.MostrarDatos();
    }
}
