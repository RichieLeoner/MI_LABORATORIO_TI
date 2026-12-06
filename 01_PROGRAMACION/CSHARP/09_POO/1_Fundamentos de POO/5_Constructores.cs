
using System;

// ==========================================
// PROGRAMA 5: CONSTRUCTORES
// ==========================================

class Producto
{
    public string Nombre;
    public double Precio;

    // El constructor tiene el mismo nombre de la clase.
    // Se ejecuta automáticamente al utilizar new.

    public Producto(string nombre, double precio)
    {
        Nombre = nombre;
        Precio = precio;
    }

    public void MostrarProducto()
    {
        Console.WriteLine($"Producto: {Nombre}");
        Console.WriteLine($"Precio: RD$ {Precio}");
    }
}

class Program
{
    static void Main()
    {
        // Enviar los datos directamente al constructor.
        Producto producto1 = new Producto("Laptop", 45000);

        Producto producto2 = new Producto("Mouse", 850);

        producto1.MostrarProducto();

        Console.WriteLine();

        producto2.MostrarProducto();
    }
}
