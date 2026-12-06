
using System;

// ==========================================
// PROGRAMA 11: ENUM
// ==========================================

// Definir los estados permitidos.
enum EstadoPedido
{
    Pendiente,
    EnProceso,
    Enviado,
    Entregado,
    Cancelado
}

class Pedido
{
    public int Numero { get; set; }
    public EstadoPedido Estado { get; set; }

    public void MostrarEstado()
    {
        Console.WriteLine($"Pedido: {Numero}");
        Console.WriteLine($"Estado: {Estado}");
    }
}

class Program
{
    static void Main()
    {
        Pedido pedido = new Pedido();

        pedido.Numero = 1001;
        pedido.Estado = EstadoPedido.EnProceso;

        pedido.MostrarEstado();

        // Cambiar el estado del pedido.
        pedido.Estado = EstadoPedido.Entregado;

        pedido.MostrarEstado();
    }
}
