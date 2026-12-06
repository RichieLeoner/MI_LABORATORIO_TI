//1-variables
string minombre = "RICHY";
int edad = 20;
bool Activo = false;
DateTime fecha = DateTime.Now;
float precio = 1.500f;
decimal descuento = 10.50m;
double descuento_2 = 10.50;
char letra = 'A';
const double PI = 3.1416;
const string mensaje = "Bienvenidos!";
var variable = "variable para todo tipo de dato";

Console.WriteLine(minombre + edad + fecha + descuento + precio + descuento_2 + letra);

Console.WriteLine("\n=== CONSTANTES ===");

Console.WriteLine($"Son contante no cambias:{PI} y {mensaje},");

// 2-casting es la conversion de un tipo de dato a otro tipo de dato, puede ser implicito o explic

//casting implicito
int valor = 200;
double total = valor;
Console.WriteLine("Implicito: " + total);

//casting explicito
double precio = 500.23;
int descuento = (int)precio;
Console.WriteLine("Explicito: " + descuento);

char letra = 'A';
int codegoAscii = letra;
Console.WriteLine("Codigo Ascii: " + codegoAscii);

string palabra = "1234556";
int numero = int.Parse(palabra); //int numero = Convert.ToInt32(palabra);
Console.WriteLine("Numero: " + numero);

string textoDecimal = "103.14";
double valor3 = double.Parse(textoDecimal);
Console.WriteLine("Numero decimal: " + valor3);

// 3-operadores aritmeticos

int valo1 = 74, valo2=90, valor3=40;

//suma
int total = valo1 + valo2 + valor3;
Console.WriteLine("El resultado de la suma es: " + (valo1 + valo2));
Console.WriteLine("Total de la suma: " + total);

//resta
int resta = valo1 - valo2;
Console.WriteLine("El resultado de la resta es: " + resta);

//multiplicacion
int multiplicacion = valo1 * valo2;
Console.WriteLine("El resultado de la multiplicacion es: " + multiplicacion);

//division
int division = valo1 / valo2;
Console.WriteLine("El resultado de la division es: " + division);

//modulo
int modulo = valo1 % valo2;
Console.WriteLine("El resultado del modulo es: " + modulo);

// 4-ingresar datos por consola

Console.WriteLine("======INTRODUZCA SUS DATOS======");
Console.WriteLine("Introduzca su nombre....");
string nombre = Console.ReadLine();
Console.WriteLine("Introduzca su edad...");
int edad = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("Indique su salario...");
double salario = Convert.ToDouble(Console.ReadLine());
Console.WriteLine("==============================");
Console.WriteLine("Nombre colocado: " + nombre);
Console.WriteLine("Edad colocada: " + edad);
Console.WriteLine("Salario colocado: " + salario);
Console.WriteLine("==============================");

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

// 6-operadores de comparacion

int A=12, B=15;
string resultado;

//Operadores mayor que
resultado = A > B ? "SI" : "NO";
Console.WriteLine(resultado);

//Operadores menor que
resultado = A < B ? "SI" : "NO";
Console.WriteLine(resultado);

//Operadores mayor o igual que
resultado = A >= B ? "SI" : "NO";
Console.WriteLine(resultado);

//Operadores menor o igual que
resultado = A <= B ? "SI" : "NO";
Console.WriteLine(resultado);

//Operadores de igualdad
resultado = A == B ? "SI" : "NO";   
Console.WriteLine(resultado);

//Operadores de desigualdad
resultado = A != B ? "SI" : "NO";
Console.WriteLine(resultado);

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

// 8-condicionales if, else

int nota = 23; //introducir: puede ser un (entrada / salida)
if (nota > 80)
{
    Console.WriteLine("Aprobado"); //introducir: (for, do while, while, switch, etc)
}
if (nota <= 70 && nota > 75) // puede haber un else 
{
    Console.WriteLine("Aprobado por los pelos"); //introducir
}
else
{
    Console.WriteLine("Reprobado"); //introducir

}

// 9-condicionales switch case

Console.WriteLine("los dias de las semanas");
int opcion = Convert.ToInt32(Console.ReadLine());

switch (opcion)
    {
    case 1: // case "texto":
        Console.WriteLine("Lunes"); //introducir
        break;
    case 2:
        Console.WriteLine("Martes");
        break;
    case 3:
        Console.WriteLine("Miercoles");
        break;
    case 4:
        Console.WriteLine("Jueves");
        break;
    case 5:
        Console.WriteLine("Viernes");
        break;
    case 6:
        Console.WriteLine("Sabado");
        break;
    case 7:
        Console.WriteLine("Domingo");
        break;
    default:
        Console.WriteLine("Opcion no valida");
        break;
}

// 10-condicionales switch case

int nota =80;
string resultado = nota switch
{
    >= 80 => "Aprobado",
    >= 70 and <= 80 => "Aprobado por los pelos",
    _ => "Reprobado"
};

Console.WriteLine(resultado);

// 11_BUCLES - WHILE

int nota = 0;
while (nota <= 4)
{
    Console.WriteLine($"tu notas es{nota}");
    if (nota == 2)
    {
        Console.WriteLine("soy nota " + nota);
    }

    nota++;
}

// 12_BUCLES - FOR

for (int f = 1; f <= 10; f++)
{
    Console.WriteLine("Numero de vuelta: " + f);
    if (f == 4)
    {
    Console.WriteLine("Soy la vuelta 4");
    }
}

Console.WriteLine("Fin del bucle");

// 13_DO WHILE

int numero;
do {
    Console.WriteLine("Introduce cero para salir");
    numero = Convert.ToInt32(Console.ReadLine());
    Console.WriteLine("Numero colocado: " + numero+"\n" + "Intente de nuevo");

}while(numero != 0);
Console.WriteLine($"Numero valido: {numero}");
Console.WriteLine("fin del programa");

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

// 14_ BUCLES_BREAK - CONTINUE

for (int f = 0; f <= 10; f+=2)
{
    if (f == 6)
    {
    continue;
    }
    Console.WriteLine("vuelta: " + f);
}


int f = 0;
while (f < 10)
{
    Console.WriteLine("vuelta: " + f);
    f++;
    if (f == 4)
    {
    break;
    }
}

// 15_Funciones

// PROGRAMA 4 — FUNCIONES (parámetros + retorno)

static int Sumar(int a, int b)
{
    return a + b; // devuelve resultado
}

static void Saludar(string nombre)
{
    Console.WriteLine("Hola " + nombre);
}

Console.WriteLine(Sumar(5, 3));
Saludar("Carlos");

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

// 16_ CLASE STRING

// string linea_exto = "@Hola a todos, bienvenidos al curso de C#"
//     + "\nEn este curso aprenderemos los fundamentos de C#"
//     + "\n¡Empecemos!";

string texto = "    HOLÁ A TODOS    ";
Console.WriteLine("Texto: " + texto);

Console.WriteLine($"Cantidad de caracteres: {texto.Length}");
Console.WriteLine($"En mayusculas: {texto.ToUpper()}");
Console.WriteLine($"En minusculas: {texto.ToLower()}");
Console.WriteLine($"Contiene(\"mundo\"): {texto.Contains("mundo")}");
Console.WriteLine($"Inicia con: {texto.StartsWith("HOLA")}");
Console.WriteLine($"Finaliza con: {texto.EndsWith("TODOS")}");
Console.WriteLine($"Posicion de: (\"LA\"): {texto.IndexOf("DO")}");
Console.WriteLine($"Subtexto(1,4): {texto.Substring(1,4)}");
Console.WriteLine($"Reemplazar(\"A TODOS\", \"MUNDO\"): {texto.Replace("A TODOS", "MUNDO")}");
Console.WriteLine($"Cortar espacios: {texto.Trim().Length}");

// 17_ARRAYS

int[] enteros = new int[6];
enteros[0] = 50;
enteros[1] = 30;
enteros[2] = 6;
enteros[3] = 112;
enteros[4] = 20000;
enteros[5] = 60;

Console.WriteLine(enteros[4]);

// 17.2_ARRAYS

// int[] numeros = [20, 15, 18, 933, 650, 80, 2, 4, 96, 78];

// Console.WriteLine(numeros[0]);

int[] numeros = [20, 4, 18, 933, 650, 80, 2, 4, 96, 78];
string[] nombres = { "Juan", "Ana", "Antonio", "Samuel", "Elizabeth" };

Console.WriteLine($"Cantidad de elementos: {numeros.Length}");
Array.Sort(numeros);
Console.WriteLine($"Array organizado enteros: {string.Join(", ", numeros)}");
Array.Sort(nombres);
Console.WriteLine($"Array organizado nombres: {string.Join(", ", nombres)}");
Array.Reverse(numeros);
Console.WriteLine($"Array alrrevés: {string.Join(", ", numeros)}");
int posicion = Array.IndexOf(nombres, "Ana");
Console.WriteLine(posicion);
Array.Clear(nombres);
Console.WriteLine($"Array alrrevés: {string.Join(", ", numeros)}");
Array.Fill(numeros, 13);
Console.WriteLine($"Array llenado con 99: {string.Join(", ", numeros)}");

// 18_ ARRAYS - OPERACIONES

int[] numeros = [12, 233, 5, 658, 45555];
int total = numeros.Sum();
Console.WriteLine("Total de suma de valores: "+total);

var Mayorque3 = numeros.Where(x => x > 12).ToArray();
Console.WriteLine("Mayores que 12: "+ string.Join(", ", Mayorque3));

int[] cantidades = (int[])numeros.Clone();
Console.WriteLine("Array numeros: "+string.Join(", ", numeros));
Console.WriteLine("Array cantidades: " + string.Join(", ",cantidades));

// 18.2_ARRAYS - OPERACIONES

int[] array1 = [10, 20, 30, 40];
int[] array2 = [1, 2, 3, 4];
int[] suma = new int[4];

for (int f = 0; f < array1.Length; f++)
{
    suma[f] = array1[f] + array2[f];
}

Console.WriteLine("Suma: " + string.Join(", ", suma));

// 19_CLASES, INTRODUCCION

//definición de la clase Persona
//2 references

class Persona
{
    string nombre = "Homero Simpson";
    int edad = 38;
    string direccion = "Calle siempre viva no. 742";
    double salario = 560;
    bool activo = true;

    //0 references
static void Main() // método principal de la clase
{
    //instanciar la clase persona
    Persona persona1 = new Persona();
    Console.WriteLine($"Nombre: {persona1.nombre} \n" +
    $"Edad: {persona1.edad}\n" +
    $"Direccion: {persona1.direccion}\n" +
    $"Salario: {persona1.salario}\n" +
    $"Activo: {persona1.activo}");
}

Console.ReadKey();
}