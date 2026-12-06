// --------------------------------------------------
// 12. MÉTODOS EXPRESIÓN (EXPRESSION-BODIED)
// Úsalos para: escribir métodos sencillos en una línea.
// --------------------------------------------------

static int Multiplicar(int a, int b) => a * b;

static void Mostrar(string texto) => Console.WriteLine(texto);

// Llamadas:
Console.WriteLine(Multiplicar(5, 4));
Mostrar("Hola");