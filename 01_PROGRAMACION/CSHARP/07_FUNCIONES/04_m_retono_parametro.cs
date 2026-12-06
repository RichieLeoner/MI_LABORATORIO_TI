// --------------------------------------------------
// 4. MÉTODO CON RETORNO Y PARÁMETROS
// Úsalo para: recibir datos y devolver un resultado.
// --------------------------------------------------

static string ObtenerSaludo(string nombre, int edad)
{
    return $"Hola {nombre}, tienes {edad} años.";
}

// Llamada:
string mensaje = ObtenerSaludo("Richy", 34);
Console.WriteLine(mensaje);
