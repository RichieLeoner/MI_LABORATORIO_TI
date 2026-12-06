// --------------------------------------------------
// 7. OPERADOR NULL (VALORES NULOS)
// Úsalos para: controlar valores que pueden ser null.
// --------------------------------------------------

string? nombre = null;

// Operador ?? : valor alternativo si es null.
string resultado = nombre ?? "Sin nombre";

Console.WriteLine(resultado);

// Operador ??= : asigna solo si la variable es null.
nombre ??= "Richy";

Console.WriteLine(nombre);

// Operador ?. : acceso seguro si no es null.
Console.WriteLine(nombre?.ToUpper());


