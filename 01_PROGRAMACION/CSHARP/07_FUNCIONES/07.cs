// --------------------------------------------------
// 7. PARÁMETROS NOMBRADOS
// Úsalos para: indicar explícitamente qué valor
// corresponde a cada parámetro.
// --------------------------------------------------

static void MostrarDatos(string nombre, int edad)
{
    Console.WriteLine($"{nombre} - {edad}");
}

// Llamada:
MostrarDatos(edad: 30, nombre: "Carlos");
