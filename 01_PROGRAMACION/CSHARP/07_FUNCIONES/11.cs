// --------------------------------------------------
// 11. PARÁMETRO PARAMS
// Úsalo para: recibir una cantidad variable de valores.
// --------------------------------------------------

static int SumarVarios(params int[] numeros)
{
    int total = 0;

    foreach (int numero in numeros)
    {
        total += numero;
    }

    return total;
}

// Llamada:
Console.WriteLine(SumarVarios(1, 2, 3, 4, 5));


