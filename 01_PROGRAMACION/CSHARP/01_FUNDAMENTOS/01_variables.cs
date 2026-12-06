// ==================================================
// BLOQUE 1: VARIABLES Y TIPOS DE DATOS
// ==================================================

// Inicialización: T_Dato N_Variable = valor;

string OTRO_nombre;                          // Declaración
int OTRO_edad;

OTRO_nombre = Console.ReadLine();            // Entrada de datos
OTRO_edad = int.Parse(Console.ReadLine());   // Entrada + conversión

// Inicialización directa
string minombre = "RICHY";
int edad = 20;
bool Activo = false;
DateTime fecha = DateTime.Now;
float precio = 1.50f;
decimal descuento = 10.50m;
double descuento_2 = 10.50;
char letra = 'A';

// Constantes
const double PI = 3.1416;
const string MENSAJE_CONSTANTE = "Bienvenidos!";

// var (inferencia de tipo)
var variable = "variable para todo tipo de dato";

// Salida de datos
Console.WriteLine($"{minombre} - {edad} - {fecha} - {descuento} - {precio} - {descuento_2} - {letra}");

Console.WriteLine("\n=== CONSTANTES ===");
Console.WriteLine($"Son constantes (no cambian): {PI} y {MENSAJE_CONSTANTE}");

Console.WriteLine("\n=== VARIABLES DE ENTRADA ===");
Console.WriteLine($"Nombre: {OTRO_nombre}, Edad: {OTRO_edad}");

