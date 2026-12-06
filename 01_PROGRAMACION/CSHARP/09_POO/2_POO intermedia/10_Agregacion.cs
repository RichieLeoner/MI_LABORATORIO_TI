
using System;

// ==========================================
// PROGRAMA 10: AGREGACIÓN
// ==========================================

class Empleado
{
    public string Nombre { get; set; }

    public Empleado(string nombre)
    {
        Nombre = nombre;
    }
}

class Departamento
{
    public string Nombre { get; set; }

    // El departamento recibe un empleado existente.
    public Empleado EmpleadoAsignado { get; set; }

    public Departamento(string nombre, Empleado empleado)
    {
        Nombre = nombre;
        EmpleadoAsignado = empleado;
    }

    public void MostrarInformacion()
    {
        Console.WriteLine($"Departamento: {Nombre}");
        Console.WriteLine($"Empleado: {EmpleadoAsignado.Nombre}");
    }
}

class Program
{
    static void Main()
    {
        // Crear primero el empleado.
        Empleado empleado = new Empleado("Carlos");

        // Asociar el empleado con el departamento.
        Departamento departamento =
            new Departamento("Tecnología", empleado);

        departamento.MostrarInformacion();
    }
}
