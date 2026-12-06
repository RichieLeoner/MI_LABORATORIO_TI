// 5-operadores de incremento y decremento

int numero = 5;
Console.WriteLine($" valor original: {numero}");
int incremento = numero++;
Console.WriteLine("El resultado del incremento es: " + incremento);
int decremento = numero--;
Console.WriteLine("El resultado del decremento es: " + decremento);

numero *= 2; // Multiplica el valor de numero por 2
Console.WriteLine($"Valor después de multiplicar por 2: {numero}"); // Imprime 12

int valor = 10;
int preIncremento = ++valor;
Console.WriteLine($"Valor después del pre-incremento: {preIncremento}"); // Imprime 11