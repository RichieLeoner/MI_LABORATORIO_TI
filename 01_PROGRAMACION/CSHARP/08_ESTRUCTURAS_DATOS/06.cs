// --------------------------------------------------
// 6. MÉTODOS PRINCIPALES DE LIST
// Úsalos para: agregar, eliminar, buscar y ordenar.
// --------------------------------------------------

List<int> valores = new List<int>
{
    30, 10, 50, 20
};

valores.Add(40);          // Agregar
valores.Remove(10);       // Eliminar por valor
valores.RemoveAt(0);      // Eliminar por posición
valores.Contains(50);     // Comprobar existencia
valores.IndexOf(50);      // Buscar posición
valores.Sort();           // Ordenar ascendente
valores.Reverse();        // Invertir orden
valores.Clear();          // Vaciar lista


