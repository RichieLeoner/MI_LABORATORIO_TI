// Archivo: PlantillaCSharp.cs
// Plantilla C# de Cero a Avanzado - Una sola hoja
// Requiere: .NET 6+ (con top-level statements) o copia dentro de `static void Main` para versiones anteriores.

 //============== Nivel Básico ==================================

// 1. Variables
int numero = 10;
double pi = 3.14;
string nombre = "Ana";
bool activo = true;
char letra = 'A';

// 2. Entrada y Salidad

string entrada = Console.ReadLine();
int variable = int.Parse(Console.ReadLine());
int variable = Convert.ToInt32(Console.ReadLine());
Console.WriteLine($"Texto, {variable} ");

Console.Write("\n esto es un sato de linia");

// casting significa convertir un tipo de dato a otro.

// casting implicito

int valor = 200;
double total = valor;
Concole.Wroteline("implicito: "+total);

// casting explicito

double precio = 500.23;
int descuento = (int)precio;
Concole.Wroteline("explicito: "+descuento);

char letra = 'A';
int codigoAsci = letras;
Console.WriteLine(codigoAsci);

string palabra = "123456";
int numero = Concole.ToInt32(palabra);
Concole.Whiteline(numero);

 // 3. Operadores en C#
int a = 5;                              // Aritméticos: +, -, *, /, %.           
int b = 3;                              // Comparación: ==, !=, <, >, <=, >=.
Console.WriteLine(a + b);               // Asignación: =, +=, -=, *=, /=, %=.
bool resultado = (a > b) && (b < 10);   // Lógicos: and(&&), or(||), not(!).
Console.WriteLine(resultado);

// ======================= Nivel Intermedio =============================

// Condicionales

// aqui vas una: (Entrada o sentecia) para el codigo fuciones 
if (condición) //(edad < 18) 
{
    Console.WriteLine(); 
} 
else if (otraCondición) //(edad == 18)
{
    Console.WriteLine();
} 
else 
{
    Console.WriteLine();
}

// Condicionales
if (edad < 18)
    Console.WriteLine("Menor de edad");
else if (edad == 18)
    Console.WriteLine("Recién mayor");
else
    Console.WriteLine("Adulto");

//  Switch-case
                      
// Switch (pattern matching disponible)
string opcion = "A";
switch (opcion)
{
    case "A":
        Console.WriteLine("Opción A");
        break;
    case "B":
        Console.WriteLine("Opción B");
        break;
    default:
        Console.WriteLine("Opción inválida");
        break;
}

// Bucles (for, while, do while)

 // Bucles (for)
for (int i = 0; i < 5; i++)
{
    Console.WriteLine("For: " + i);
}

// Bucles (while)

int j = 0;
while (j < 5)
{
    Console.WriteLine("While: " + j);
    j++;
}

// Bucles (do while)
int k = 0;
do
{
    Console.WriteLine("Do-While: " + k);
    k++;
} while (k < 5);

// 1. Arreglo de una sola dimensión
// Declaración y asignación
int[] numeros = new int[3];        // Arreglo con espacio para 3 enteros
numeros[0] = 10;
numeros[1] = 20;
numeros[2] = 30;

// También puedes declarar e inicializar directamente
int[] edades = { 25, 30, 35 };

// Acceso a un valor
Console.WriteLine(edades[1]);     // Muestra 30

// 2. Recorrer un arreglo con un bucle
int[] datos = { 5, 10, 15 };

for (int i = 0; i < datos.Length; i++)
{
    Console.WriteLine("Elemento: " + datos[i]);
}

// Usando foreach (más simple)
foreach (int valor in datos)
{
    Console.WriteLine("Dato: " + valor);
}

//  3. Arreglo de tipo string
string[] nombres = { "Juan", "Ana", "Luis" };
Console.WriteLine(nombres[0]);    // Muestra "Juan"

// 4. Arreglo multidimensional (matriz 2D)
// Matriz de 2x2
int[,] matriz = new int[2, 2];
matriz[0, 0] = 1;
matriz[0, 1] = 2;
matriz[1, 0] = 3;
matriz[1, 1] = 4;

// Recorrer matriz
for (int fila = 0; fila < 2; fila++)
{
    for (int col = 0; col < 2; col++)
    {
        Console.WriteLine("Valor: " + matriz[fila, col]);
    }
}

// 5. Arreglo de objetos personalizados
class Persona
{
    public string Nombre;
}

Persona[] personas = new Persona[2];
personas[0] = new Persona() { Nombre = "Carlos" };
personas[1] = new Persona() { Nombre = "Maria" };

Console.WriteLine(personas[1].Nombre); // Muestra "Maria"

// 6. Métodos útiles con arreglos
int[] valores = { 4, 2, 8, 1 };

// Ordenar arreglo
Array.Sort(valores);

// Invertir arreglo
Array.Reverse(valores);

// Buscar un elemento
int posicion = Array.IndexOf(valores, 8);
Console.WriteLine("Posición del 8: " + posicion);

// 1. Crear una lista de enteros
using System.Collections.Generic;

List<int> numeros = new List<int>();
numeros.Add(10);     // Agrega un valor
numeros.Add(20);
numeros.Add(30);

Console.WriteLine(numeros[1]);    // Muestra 20

// 2. Inicializar una lista con valores
List<string> nombres = new List<string> { "Ana", "Luis", "Pedro" };
Console.WriteLine(nombres[0]);   // Muestra "Ana"

// 3. Recorrer una lista
foreach (string nombre in nombres)
{
    Console.WriteLine(nombre);
}

// 4. Operaciones básicas con listas
List<int> lista = new List<int> { 5, 10, 15 };

lista.Add(20);                  // Agrega al final
lista.Insert(1, 8);             // Inserta en la posición 1
lista.Remove(10);              // Elimina el valor 10
lista.RemoveAt(2);             // Elimina el elemento en la posición 2
lista.Clear();                 // Borra toda la lista

// 5. Buscar elementos
List<int> edades = new List<int> { 18, 25, 30, 25 };

bool existe = edades.Contains(30);        // true
int posicion = edades.IndexOf(25);        // 1 (primera aparición)
int ultima = edades.LastIndexOf(25);      // 3 (última aparición)

// 6. Listas de objetos personalizados
class Persona
{
    public string Nombre;
    public int Edad;
}

List<Persona> personas = new List<Persona>();
personas.Add(new Persona { Nombre = "Carlos", Edad = 28 });
personas.Add(new Persona { Nombre = "Lucía", Edad = 35 });

Console.WriteLine(personas[1].Nombre);   // Muestra "Lucía"

//  7. Ordenar y otras funciones
List<int> datos = new List<int> { 3, 1, 5, 2 };
datos.Sort();           // Ordena ascendente: 1,2,3,5
datos.Reverse();        // Invertir el orden

//======================= Nivel Avanzado ================================
