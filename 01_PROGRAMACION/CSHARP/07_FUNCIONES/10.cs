// --------------------------------------------------
// 10. PARÁMETRO IN
// Úsalo para: recibir un valor sin permitir
// modificarlo dentro del método.
// --------------------------------------------------

static void MostrarNumero(in int numero)
{
    Console.WriteLine(numero);
}

// Llamada:
int numeroFijo = 50;
MostrarNumero(in numeroFijo);
