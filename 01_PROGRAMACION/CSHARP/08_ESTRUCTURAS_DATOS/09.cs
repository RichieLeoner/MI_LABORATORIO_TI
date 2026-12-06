// --------------------------------------------------
// 9. HASHSET
// Úsalo para: almacenar elementos únicos,
// evitando duplicados.
// --------------------------------------------------

HashSet<int> conjunto = new HashSet<int>();

conjunto.Add(10);
conjunto.Add(20);
conjunto.Add(10); // No agrega duplicado

Console.WriteLine(conjunto.Count); // 2

conjunto.Contains(20); // Comprobar existencia

conjunto.Remove(10); // Eliminar


