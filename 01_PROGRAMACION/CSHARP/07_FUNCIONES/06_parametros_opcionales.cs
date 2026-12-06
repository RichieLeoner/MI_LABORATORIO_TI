// --------------------------------------------------
// 6. PARÁMETROS OPCIONALES
// Úsalos para: permitir que un parámetro tenga
// un valor predeterminado.
// --------------------------------------------------

static void Registrar(string nombre, int edad = 18)
{
    Console.WriteLine($"{nombre} - {edad}");
}

// Llamadas:
Registrar("Ana");
Registrar("Luis", 25);











