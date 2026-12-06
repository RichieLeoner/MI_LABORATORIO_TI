
using System;

// ==========================================
// PROGRAMA 16: MÚLTIPLES INTERFACES
// ==========================================

// Primera interfaz.
interface IImprimible
{
    void Imprimir();
}

// Segunda interfaz.
interface IGuardable
{
    void Guardar();
}

// Una clase puede implementar varias interfaces.
class Documento : IImprimible, IGuardable
{
    public void Imprimir()
    {
        Console.WriteLine("Documento enviado a impresión.");
    }

    public void Guardar()
    {
        Console.WriteLine("Documento guardado.");
    }
}

class Program
{
    static void Main()
    {
        Documento documento = new Documento();

        documento.Imprimir();
        documento.Guardar();
    }
}
