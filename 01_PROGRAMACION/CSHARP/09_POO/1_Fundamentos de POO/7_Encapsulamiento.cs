
using System;

// ==========================================
// PROGRAMA 7: ENCAPSULAMIENTO
// ==========================================

class CuentaBancaria
{
    // private impide acceder directamente al campo
    // desde fuera de esta clase.
    private double saldo;

    // Constructor para establecer el saldo inicial.
    public CuentaBancaria(double saldoInicial)
    {
        saldo = saldoInicial;
    }

    // Método para depositar dinero.
    public void Depositar(double cantidad)
    {
        if (cantidad > 0)
        {
            saldo += cantidad;

            Console.WriteLine("Depósito realizado.");
        }
        else
        {
            Console.WriteLine("Cantidad no válida.");
        }
    }

    // Método para retirar dinero.
    public void Retirar(double cantidad)
    {
        if (cantidad > 0 && cantidad <= saldo)
        {
            saldo -= cantidad;

            Console.WriteLine("Retiro realizado.");
        }
        else
        {
            Console.WriteLine("Fondos insuficientes o cantidad no válida.");
        }
    }

    // Método para consultar el saldo sin modificarlo.
    public void ConsultarSaldo()
    {
        Console.WriteLine($"Saldo disponible: RD$ {saldo}");
    }
}

class Program
{
    static void Main()
    {
        CuentaBancaria cuenta = new CuentaBancaria(10000);

        cuenta.ConsultarSaldo();

        cuenta.Depositar(5000);

        cuenta.Retirar(2000);

        cuenta.ConsultarSaldo();
    }
}
