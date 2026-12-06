//1-variables

//inicialización: T_Datos N_variables = valor;

String OTRO_nombre;
int OTRO_edad;

OTRO_nombre = Console.ReadLine(); //ENTRADA DE DATOS
OTRO_edad = int.Parse(Console.ReadLine());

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

Console.WriteLine("\n=== VARIABLES DE ENTRADA ===");
Console.WriteLine($"Nombre: {OTRO_nombre}, Edad: {OTRO_edad}");
