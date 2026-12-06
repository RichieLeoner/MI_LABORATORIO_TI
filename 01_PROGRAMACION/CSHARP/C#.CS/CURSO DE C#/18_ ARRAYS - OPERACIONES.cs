// 18_ ARRAYS - OPERACIONES

int[] numeros = [12, 233, 5, 658, 45555];
int total = numeros.Sum();
Console.WriteLine("Total de suma de valores: "+total);

var Mayorque3 = numeros.Where(x => x > 12).ToArray();
Console.WriteLine("Mayores que 12: "+ string.Join(", ", Mayorque3));

int[] cantidades = (int[])numeros.Clone();
Console.WriteLine("Array numeros: "+string.Join(", ", numeros));
Console.WriteLine("Array cantidades: " + string.Join(", ",cantidades));