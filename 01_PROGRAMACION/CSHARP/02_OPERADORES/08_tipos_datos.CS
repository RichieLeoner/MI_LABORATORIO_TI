// --------------------------------------------------
// 8. OPERADOR DE TIPO
// Úsalo para: comprobar o convertir tipos de datos.
// --------------------------------------------------

object dato = "Hola";

// is: comprueba si un valor pertenece a un tipo.
Console.WriteLine(dato is string); // true

// as: intenta convertir a un tipo compatible.
string? texto = dato as string;

Console.WriteLine(texto);


