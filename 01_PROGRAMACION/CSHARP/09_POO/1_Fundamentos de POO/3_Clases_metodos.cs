
using System;

// ==========================================
// PROGRAMA 3: MÉTODOS
// ==========================================

class Calculadora
{
    // Método que suma dos números.
    public void Sumar(double numero1, double numero2)
    {
        double resultado = numero1 + numero2;

        Console.WriteLine($"Suma: {resultado}");
    }

    // Método que resta dos números.
    public void Restar(double numero1, double numero2)
    {
        double resultado = numero1 - numero2;

        Console.WriteLine($"Resta: {resultado}");
    }

    // Método que multiplica dos números.
    public void Multiplicar(double numero1, double numero2)
    {
        double resultado = numero1 * numero2;

        Console.WriteLine($"Multiplicación: {resultado}");
    }
}

class Program
{
    static void Main()
    {
        // Crear un objeto calculadora.
        Calculadora calculadora = new Calculadora();

        // Ejecutar los métodos.
        calculadora.Sumar(20, 10);
        calculadora.Restar(20, 10);
        calculadora.Multiplicar(20, 10);
    }
}
