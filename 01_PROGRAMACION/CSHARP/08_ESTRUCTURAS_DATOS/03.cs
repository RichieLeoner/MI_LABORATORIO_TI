// --------------------------------------------------
// 3. ARRAYS MULTIDIMENSIONALES (MATRICES)
// Úsalos para: organizar datos en filas y columnas.
// --------------------------------------------------

int[,] matriz =
{
    { 1, 2, 3 },
    { 4, 5, 6 }
};

Console.WriteLine(matriz[0, 1]); // 2

Console.WriteLine(matriz.GetLength(0)); // Filas
Console.WriteLine(matriz.GetLength(1)); // Columnas


