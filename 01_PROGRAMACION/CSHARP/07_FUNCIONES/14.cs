
// --------------------------------------------------
// 14. RECURSIVIDAD
// Úsala para: hacer que un método se llame a sí mismo.
// --------------------------------------------------

static int Factorial(int numero)
{
    if (numero <= 1)
    {
        return 1;
    }

    return numero * Factorial(numero - 1);
}

// Llamada:
Console.WriteLine(Factorial(5)); // 120



