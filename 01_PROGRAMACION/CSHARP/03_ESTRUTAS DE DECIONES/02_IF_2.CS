// ==================================================
// BLOQUE 5: CONTROL DE FLUJO
// ==================================================

// break     → Sale completamente de un ciclo o switch
// continue  → Salta a la siguiente iteración del ciclo
// return    → Sale del método actual
// goto      → Salta a una etiqueta (poco recomendado)

for (int i = 1; i <= 10; i++)
{
    if (i == 5)
        continue;       // Salta el 5

    if (i == 8)
        break;          // Sale del ciclo al llegar a 8

    Console.WriteLine(i);
}
