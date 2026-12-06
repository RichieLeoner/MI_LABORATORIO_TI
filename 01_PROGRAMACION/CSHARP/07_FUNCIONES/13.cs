// --------------------------------------------------
// 13. MÉTODOS GENÉRICOS
// Úsalos para: trabajar con diferentes tipos de datos.
// --------------------------------------------------

static void MostrarDato<T>(T dato)
{
    Console.WriteLine(dato);
}

// Llamadas:
MostrarDato<int>(100);
MostrarDato<string>("Richy");
MostrarDato<double>(10.5);
