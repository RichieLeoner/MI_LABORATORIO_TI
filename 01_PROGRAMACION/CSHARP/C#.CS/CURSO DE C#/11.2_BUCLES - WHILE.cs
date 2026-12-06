int numero = 1;
const int valor = 8;
Console.WriteLine("Tabla del : " + valor);

while (numero <= 10)
{
    Console.WriteLine($"{\valor} X {\numero} = {\valor*numero}");
    numero++;
}
Console.WriteLine("Fin de la tabla");