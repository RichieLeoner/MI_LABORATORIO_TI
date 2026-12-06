// --------------------------------------------------
// 13. ORDENAR Y FILTRAR CON LINQ
// Úsalo para: consultar, filtrar y transformar colecciones.
// --------------------------------------------------

List<int> edadesPersonas =
    new List<int> { 15, 20, 30, 12, 25 };

// Filtrar
var mayores = edadesPersonas
    .Where(edad => edad >= 18);

// Ordenar
var ordenados = edadesPersonas
    .OrderBy(edad => edad);

// Transformar
var duplicados = edadesPersonas
    .Select(edad => edad * 2);

foreach (int edad in mayores)
{
    Console.WriteLine(edad);
}


