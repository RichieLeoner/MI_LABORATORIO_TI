// 15.1_CLASE MATH

//potenciación  23 clases string
int numero = 4;
double numero2 = 50.53;
Console.WriteLine("Potenciacion: " + Math.Pow(numero, 3));
Console.WriteLine("Raíz cuadrada: " + Math.Sqrt(numero));
Console.WriteLine("Valor absoluto: " + Math.Abs(numero));
Console.WriteLine("redondeo hacia arriba: " + Math.Ceiling(numero2));
Console.WriteLine("redondeo hacia abajo: " + Math.Floor(numero2));
Console.WriteLine("redondeo normal: " + Math.Round(numero2));
Console.WriteLine("maximo valor: " + Math.Max(numero, numero2));
Console.WriteLine("minimo valor: " + Math.Min(numero, numero2));
Console.WriteLine("Valor de PI: " + Math.PI);

Console.WriteLine("Indique el radio del circulo");
double radio = Convert.ToDouble(Console.ReadLine());

double area = Math.PI * Math.Pow(radio, 2);

Console.WriteLine("Area del circulo: " + Math.Round(area));
