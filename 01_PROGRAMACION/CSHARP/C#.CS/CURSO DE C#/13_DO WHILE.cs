// 13_DO WHILE

int numero;
do {
    Console.WriteLine("Introduce cero para salir");
    numero = Convert.ToInt32(Console.ReadLine());
    Console.WriteLine("Numero colocado: " + numero+"\n" + "Intente de nuevo");

}while(numero != 0);
Console.WriteLine($"Numero valido: {numero}");
Console.WriteLine("fin del programa");
