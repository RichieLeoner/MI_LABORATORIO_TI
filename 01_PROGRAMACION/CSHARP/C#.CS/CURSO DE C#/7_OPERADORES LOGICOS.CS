// 7-operadores logicos

int numero1 = 40, numero2 = 30, numero3 = 20;
bool resultado;

// O perador AND
resultado = numero1 > numero2;
Console.WriteLine(resultado);
// O perador AND
resultado = (numero1 > numero2) && (numero2 > numero3);
Console.WriteLine(resultado);

// O perador OR
resultado = (numero1 > numero2) || (numero2 < numero3);
Console.WriteLine(resultado);

// O perador NOT
resultado = !(numero1 > numero2);
Console.WriteLine(resultado);
