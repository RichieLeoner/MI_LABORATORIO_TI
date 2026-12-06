// 13.2_DO WHILE

int numero = 0;
while (numero != 3)
{
    Console.WriteLine("Introduce #3 para salir");
    numero = Convert.ToInt32(Console.ReadLine());
    Console.WriteLine("Numero colocado: " + numero + "\n" +
    " Intente de nuevo...");
}

Console.WriteLine($"Numero valido: {numero}");
Console.WriteLine("fin del programa");