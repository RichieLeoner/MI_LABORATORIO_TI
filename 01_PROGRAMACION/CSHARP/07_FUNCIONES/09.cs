// --------------------------------------------------
// 9. PARÁMETRO OUT
// Úsalo para: devolver un valor adicional mediante
// un parámetro.
// --------------------------------------------------

static void ObtenerResultado(out int resultado)
{
    resultado = 100;
}

// Llamada:
ObtenerResultado(out int valor);
Console.WriteLine(valor);