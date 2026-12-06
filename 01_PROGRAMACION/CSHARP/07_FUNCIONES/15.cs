
// --------------------------------------------------
// 15. FUNCIONES LAMBDA
// Úsalas para: crear funciones anónimas y expresiones
// cortas que se pueden almacenar o pasar como argumento.
// --------------------------------------------------

Func<int, int, int> sumar = (a, b) => a + b;

Action<string> saludar = nombre =>
    Console.WriteLine($"Hola {nombre}");

Console.WriteLine(sumar(10, 5));
saludar("Richy");


