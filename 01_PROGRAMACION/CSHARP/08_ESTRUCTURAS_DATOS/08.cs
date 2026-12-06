// --------------------------------------------------
// 8. OPERACIONES DE DICTIONARY
// Úsalas para: consultar, modificar y eliminar
// elementos mediante una clave.
// --------------------------------------------------

edades["Carlos"] = 26; // Modificar

edades.ContainsKey("María"); // Buscar clave

edades.Remove("María"); // Eliminar

if (edades.TryGetValue("Carlos", out int edad))
{
    Console.WriteLine(edad);
}


