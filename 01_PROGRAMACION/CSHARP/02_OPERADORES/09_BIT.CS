// --------------------------------------------------
// 9. OPERADORES BIT A BIT
// Úsalos para: trabajar directamente con los bits.
// --------------------------------------------------

int n1 = 5; // 0101
int n2 = 3; // 0011

Console.WriteLine(n1 & n2);  // AND: 1
Console.WriteLine(n1 | n2);  // OR: 7
Console.WriteLine(n1 ^ n2);  // XOR: 6
Console.WriteLine(~n1);      // NOT: -6
Console.WriteLine(n1 << 1);  // Desplazar izquierda: 10
Console.WriteLine(n1 >> 1);  // Desplazar derecha: 2
