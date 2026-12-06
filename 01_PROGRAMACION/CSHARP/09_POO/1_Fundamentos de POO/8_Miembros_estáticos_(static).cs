
using System;

// ==========================================
// PROGRAMA 8: MIEMBROS STATIC
// ==========================================

class Contador
{
    // El atributo static es compartido por todos los objetos.
    public static int TotalObjetos = 0;

    public Contador()
    {
        // Cada vez que se crea un objeto aumenta el contador.
        TotalObjetos++;
    }

    // Método static: se puede ejecutar desde la clase.
    public static void MostrarTotal()
    {
        Console.WriteLine($"Objetos creados: {TotalObjetos}");
    }
}

class Program
{
    static void Main()
    {
        // Crear tres objetos.
        Contador objeto1 = new Contador();
        Contador objeto2 = new Contador();
        Contador objeto3 = new Contador();

        // Llamar al método directamente desde la clase.
        Contador.MostrarTotal();
    }
}
