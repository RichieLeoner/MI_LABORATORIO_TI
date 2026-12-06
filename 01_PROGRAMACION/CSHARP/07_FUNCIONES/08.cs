
// --------------------------------------------------
// 8. PARÁMETRO REF
// Úsalo para: permitir que un método modifique
// directamente una variable existente.
// --------------------------------------------------

static void Aumentar(ref int numero)
{
    numero += 10;
}

// Llamada:
int cantidad = 5;
Aumentar(ref cantidad);
Console.WriteLine(cantidad); // 15