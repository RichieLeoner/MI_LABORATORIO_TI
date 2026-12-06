// --------------------------------------------------
// 5. LISTAS (LIST)
// Úsalas para: almacenar elementos y modificar
// dinámicamente la cantidad de elementos.
// --------------------------------------------------

List<string> nombres = new List<string>();

nombres.Add("Pedro");
nombres.Add("Ana");
nombres.Add("Luis");

nombres.Remove("Ana");

Console.WriteLine(nombres[0]);
Console.WriteLine(nombres.Count);


