

// --------------------------------------------------
// 5. SOBRECARGA DE MÉTODOS
// Úsala para: tener varios métodos con el mismo nombre,
// pero con diferentes parámetros.
// --------------------------------------------------

static int Calcular(int a, int b)
{
    return a + b;
}

static double Calcular(double a, double b)
{
    return a + b;
}

static int Calcular(int a, int b, int c)
{
    return a + b + c;
}

// Llamadas:
Console.WriteLine(Calcular(5, 3));
Console.WriteLine(Calcular(5.5, 2.5));
Console.WriteLine(Calcular(2, 3, 4));


