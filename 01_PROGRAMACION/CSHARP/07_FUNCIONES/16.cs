
// --------------------------------------------------
// 16. DELEGADOS
// Úsalos para: guardar una referencia a un método.
// --------------------------------------------------

delegate int Operacion(int a, int b);

static int Restar(int a, int b)
{
    return a - b;
}

// Llamada:
Operacion operacion = Restar;
Console.WriteLine(operacion(10, 3));
