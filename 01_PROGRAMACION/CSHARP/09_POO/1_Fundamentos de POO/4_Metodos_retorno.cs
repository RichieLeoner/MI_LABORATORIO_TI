
using System;

// ==========================================
// PROGRAMA 4: MÉTODOS CON RETORNO
// ==========================================

class Operaciones
{
    // double indica que el método devuelve un número decimal.
    // return entrega el resultado al lugar donde se llamó.

    public double CalcularArea(double ancho, double alto)
    {
        double resultado = ancho * alto;

        return resultado;
    }

    public double CalcularPromedio(double n1, double n2, double n3)
    {
        double promedio = (n1 + n2 + n3) / 3;

        return promedio;
    }
}

class Program
{
    static void Main()
    {
        Operaciones operaciones = new Operaciones();

        // Guardar el resultado devuelto por el método.
        double area = operaciones.CalcularArea(10, 5);

        double promedio = operaciones.CalcularPromedio(80, 90, 100);

        Console.WriteLine($"Área: {area}");
        Console.WriteLine($"Promedio: {promedio}");
    }
}
