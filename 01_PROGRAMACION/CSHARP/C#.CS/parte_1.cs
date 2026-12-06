// ####################################################################################
// PLANTILLA MAESTRA C# — PARTE 1 de 4  (carpetas 00 a 04)
//
// CÓMO USARLA:
//   Cada bloque entre  ">>> ARCHIVO:"  y  "<<< FIN"  es UN programa independiente.
//   Crea la carpeta y el archivo indicado, copia solo ese bloque y ejecútalo con:
//        dotnet run nombre_archivo.cs        (.NET 10 o superior)
//
// REGLA DE ORO en cada archivo:
//   1) using (si hacen falta)  2) instrucciones que se ejecutan  3) clases/enums/records al final
// ####################################################################################


// ====================================================================================
// >>> ARCHIVO: CSHARP/00_INICIO/01_estructura_programa.cs
// ====================================================================================

// Un programa de C# moderno puede ser solo esto (instrucciones de nivel superior):
Console.WriteLine("¡Hola, mundo!");

// Comentario de una línea
/* Comentario
   de varias líneas */
/// <summary>Comentario de documentación (XML), se usa sobre clases y métodos.</summary>

// Comandos útiles de la terminal:
//   dotnet --version          → ver versión instalada
//   dotnet run archivo.cs     → ejecutar un archivo suelto
//   dotnet new console        → crear un proyecto de consola
//   dotnet build              → compilar
//   dotnet run                → ejecutar el proyecto
// <<< FIN 01_estructura_programa.cs


// ====================================================================================
// >>> ARCHIVO: CSHARP/01_FUNDAMENTOS/01_variables.cs
// ====================================================================================

// Sintaxis: TipoDeDato nombreVariable = valor;

// Declarar primero y asignar después
string nombre;
int edad;

nombre = "Richy";
edad = 20;

// Inicialización directa
string ciudad = "Santo Domingo";
bool activo = true;

// var: el compilador deduce el tipo (debe tener valor inicial)
var contador = 0;          // int
var mensaje = "Hola";      // string

// Varias variables del mismo tipo
int a = 1, b = 2, c = 3;

// Reglas de nombres:
//  - Empiezan con letra o _  (no con número)
//  - Distinguen mayúsculas de minúsculas: edad ≠ Edad
//  - No pueden ser palabras reservadas (int, class, for...)
//  - Convención: camelCase para variables → nombreCompleto

Console.WriteLine($"{nombre} - {edad} - {ciudad} - {activo} - {contador} - {mensaje} - {a + b + c}");
// <<< FIN 01_variables.cs


// ====================================================================================
// >>> ARCHIVO: CSHARP/01_FUNDAMENTOS/02_tipos_datos.cs
// ====================================================================================

// --- Enteros ---
byte  pequeño = 255;                 // 0 a 255
short corto = 32000;                 // -32,768 a 32,767
int   entero = 2_000_000_000;        // ±2,147 millones (el más usado)
long  grande = 9_000_000_000L;       // sufijo L

// --- Decimales ---
float   flotante = 1.50f;            // sufijo f  (≈7 dígitos)
double  doble = 10.50;               // ≈15 dígitos (por defecto)
decimal dinero = 10.50m;             // sufijo m  (ideal para dinero)

// --- Otros ---
char     letra = 'A';                // comillas simples
string   texto = "Hola";             // comillas dobles
bool     verdadero = true;           // true o false
DateTime fecha = DateTime.Now;
object   cualquiera = 42;            // puede guardar cualquier tipo

Console.WriteLine($"{pequeño} {corto} {entero} {grande}");
Console.WriteLine($"{flotante} {doble} {dinero}");
Console.WriteLine($"{letra} {texto} {verdadero} {fecha} {cualquiera}");

// Rangos y tamaños
Console.WriteLine($"int: {int.MinValue} a {int.MaxValue}");
Console.WriteLine($"Tamaño de int: {sizeof(int)} bytes");
Console.WriteLine($"Tipo de 'doble': {doble.GetType()}");

// Valores por defecto
Console.WriteLine(default(int));     // 0
Console.WriteLine(default(bool));    // False
Console.WriteLine(default(string) ?? "null");
// <<< FIN 02_tipos_datos.cs


// ====================================================================================
// >>> ARCHIVO: CSHARP/01_FUNDAMENTOS/03_constantes.cs
// ====================================================================================

// const: el valor se define al escribir el código y NUNCA cambia.
const double PI = 3.1416;
const string MENSAJE_CONSTANTE = "¡Bienvenidos!";
const int DIAS_SEMANA = 7;

Console.WriteLine($"{PI} - {MENSAJE_CONSTANTE} - {DIAS_SEMANA}");

// PI = 3.14;   // ERROR: no se puede modificar una constante

// readonly: se asigna una vez (en declaración o constructor). Se usa dentro de clases.
// Convención: constantes en MAYÚSCULAS_CON_GUION_BAJO o PascalCase.
// <<< FIN 03_constantes.cs


// ====================================================================================
// >>> ARCHIVO: CSHARP/01_FUNDAMENTOS/04_entrada_salida.cs
// ====================================================================================

// --- SALIDA ---
Console.Write("Sin salto de línea. ");
Console.WriteLine("Con salto de línea.");
Console.WriteLine("Tabulación:\tTexto\nNueva línea");

// --- ENTRADA ---
Console.Write("Escribe tu nombre: ");
string? nombre = Console.ReadLine();          // devuelve string? (puede ser null)

Console.Write("Escribe tu edad: ");
int edad = int.Parse(Console.ReadLine() ?? "0");

Console.WriteLine($"Hola {nombre}, tienes {edad} años.");

// --- FORMATOS ---
decimal precio = 1234.5m;
double porcentaje = 0.856;
DateTime hoy = DateTime.Now;

Console.WriteLine($"Moneda:   {precio:C}");          // $1,234.50
Console.WriteLine($"Miles:    {precio:N0}");         // 1,235
Console.WriteLine($"Decimales:{precio:F2}");         // 1234.50
Console.WriteLine($"Porcentaje: {porcentaje:P1}");   // 85.6 %
Console.WriteLine($"Fecha:    {hoy:dd/MM/yyyy HH:mm}");
Console.WriteLine($"Alineado: [{nombre,10}] [{nombre,-10}]");

// Esperar una tecla
Console.WriteLine("Presiona una tecla para salir...");
Console.ReadKey();
// <<< FIN 04_entrada_salida.cs


// ====================================================================================
// >>> ARCHIVO: CSHARP/01_FUNDAMENTOS/05_conversion_datos.cs
// ====================================================================================

// 1. CONVERSIÓN IMPLÍCITA (automática, sin pérdida)
int entero = 10;
double decimalAuto = entero;               // 10 → 10.0

// 2. CONVERSIÓN EXPLÍCITA / CAST (puede perder datos)
double precio = 9.99;
int truncado = (int)precio;                // 9 (corta decimales, NO redondea)
Console.WriteLine($"{decimalAuto} - {truncado}");

// 3. DE TEXTO A NÚMERO
string textoNumero = "123";
int conParse = int.Parse(textoNumero);                 // falla si no es número
int conConvert = Convert.ToInt32(textoNumero);

// 4. TryParse (RECOMENDADO): no lanza error
Console.Write("Escribe un número: ");
string? entrada = Console.ReadLine();

if (int.TryParse(entrada, out int numero))
{
    Console.WriteLine($"Número válido: {numero}");
}
else
{
    Console.WriteLine("Eso no es un número válido.");
}

// 5. DE NÚMERO A TEXTO
string comoTexto = 456.ToString();
string conFormato = 3.14159.ToString("F2");            // "3.14"

// 6. OTROS
bool esBool = bool.Parse("true");
double esDouble = double.Parse("10.5", System.Globalization.CultureInfo.InvariantCulture);
Console.WriteLine($"{conParse} {conConvert} {comoTexto} {conFormato} {esBool} {esDouble}");
// <<< FIN 05_conversion_datos.cs


// ====================================================================================
// >>> ARCHIVO: CSHARP/01_FUNDAMENTOS/06_strings.cs
// ====================================================================================
using System.Text;

string frase = "  Aprendiendo C# desde cero  ";

Console.WriteLine(frase.Length);                  // cantidad de caracteres
Console.WriteLine(frase.Trim());                  // quita espacios de los extremos
Console.WriteLine(frase.ToUpper());               // MAYÚSCULAS
Console.WriteLine(frase.ToLower());               // minúsculas
Console.WriteLine(frase.Trim().Substring(0, 11)); // "Aprendiendo"
Console.WriteLine(frase.Replace("cero", "cero absoluto"));
Console.WriteLine(frase.Contains("C#"));          // True
Console.WriteLine(frase.Trim().StartsWith("Apren")); // True
Console.WriteLine(frase.Trim().EndsWith("cero"));    // True
Console.WriteLine(frase.IndexOf("C#"));           // posición donde aparece

// Dividir y unir
string[] palabras = frase.Trim().Split(' ');
Console.WriteLine(string.Join("-", palabras));

// Comprobar vacío
string vacio = "   ";
Console.WriteLine(string.IsNullOrWhiteSpace(vacio));   // True

// Interpolación, concatenación y string.Format
string nombre = "Richy";
Console.WriteLine($"Hola {nombre}");                   // interpolación (recomendado)
Console.WriteLine("Hola " + nombre);                   // concatenación
Console.WriteLine(string.Format("Hola {0}", nombre));

// Texto literal y multilínea
string ruta = @"C:\Proyectos\CSharp";
string multilinea = """
    Línea 1
    Línea 2
    """;
Console.WriteLine(ruta);
Console.WriteLine(multilinea);

// Comparar
Console.WriteLine("abc".Equals("ABC", StringComparison.OrdinalIgnoreCase)); // True

// StringBuilder: eficiente para construir texto en bucles
var sb = new StringBuilder();
for (int i = 1; i <= 5; i++)
{
    sb.Append(i).Append(' ');
}
Console.WriteLine(sb.ToString());

// Recorrer caracteres
foreach (char letra in "Hola")
{
    Console.Write($"[{letra}]");
}
Console.WriteLine();
// <<< FIN 06_strings.cs


// ====================================================================================
// >>> ARCHIVO: CSHARP/01_FUNDAMENTOS/07_math_random_fechas.cs
// ====================================================================================

// --- Math ---
Console.WriteLine(Math.Pow(2, 3));        // 8  (potencia)
Console.WriteLine(Math.Sqrt(16));         // 4  (raíz)
Console.WriteLine(Math.Abs(-7));          // 7
Console.WriteLine(Math.Max(3, 9));        // 9
Console.WriteLine(Math.Min(3, 9));        // 3
Console.WriteLine(Math.Round(3.567, 2));  // 3.57
Console.WriteLine(Math.Ceiling(3.1));     // 4 (hacia arriba)
Console.WriteLine(Math.Floor(3.9));       // 3 (hacia abajo)
Console.WriteLine(Math.PI);

// --- Random ---
Random azar = new Random();
Console.WriteLine(azar.Next(1, 11));      // entero entre 1 y 10
Console.WriteLine(azar.NextDouble());     // decimal entre 0 y 1

// --- DateTime ---
DateTime ahora = DateTime.Now;
DateTime hoy = DateTime.Today;
DateTime navidad = new DateTime(2026, 12, 25);

Console.WriteLine(ahora.Year);
Console.WriteLine(ahora.Month);
Console.WriteLine(ahora.DayOfWeek);
Console.WriteLine(ahora.AddDays(10));
Console.WriteLine(navidad.ToString("dd/MM/yyyy"));

// --- TimeSpan: diferencia entre fechas ---
TimeSpan faltan = navidad - hoy;
Console.WriteLine($"Faltan {faltan.Days} días para Navidad");
// <<< FIN 07_math_random_fechas.cs


// ====================================================================================
// >>> ARCHIVO: CSHARP/02_OPERADORES/01_aritmeticos.cs
// ====================================================================================
// Úsalos para: realizar cálculos matemáticos.

int a = 10, b = 3;
Console.WriteLine(a + b);   // Suma: 13
Console.WriteLine(a - b);   // Resta: 7
Console.WriteLine(a * b);   // Multiplicación: 30
Console.WriteLine(a / b);   // División entera: 3  (descarta decimales)
Console.WriteLine(a % b);   // Módulo (residuo): 1

// División con decimales: al menos un número debe ser decimal
double division = 10.0 / 3.0;
Console.WriteLine(division);        // 3.3333...
Console.WriteLine((double)a / b);   // 3.3333... (cast)

// Precedencia: primero ( ), luego * / %, luego + -
Console.WriteLine(2 + 3 * 4);       // 14
Console.WriteLine((2 + 3) * 4);     // 20
// <<< FIN 01_aritmeticos.cs


// ====================================================================================
// >>> ARCHIVO: CSHARP/02_OPERADORES/02_asignacion.cs
// ====================================================================================
// Úsalos para: asignar o actualizar el valor de variables.

int x = 10;     // Asignación simple
x += 5;         // x = x + 5  → 15
x -= 3;         // x = x - 3  → 12
x *= 2;         // x = x * 2  → 24
x /= 4;         // x = x / 4  → 6
x %= 4;         // x = x % 4  → 2
Console.WriteLine(x);

// Asignación a nivel de bits
int y = 5;
y &= 3;         // AND
y |= 2;         // OR
y ^= 1;         // XOR
y <<= 1;        // desplazar izquierda
y >>= 1;        // desplazar derecha
Console.WriteLine(y);
// <<< FIN 02_asignacion.cs


// ====================================================================================
// >>> ARCHIVO: CSHARP/02_OPERADORES/03_incremento_decremento.cs
// ====================================================================================
// Úsalos para: aumentar o disminuir el valor de una variable en 1.

int contador = 5;
contador++;     // 6  (post-incremento)
++contador;     // 7  (pre-incremento)
contador--;     // 6
--contador;     // 5
Console.WriteLine(contador);

// Diferencia entre pre y post
int n = 5;
Console.WriteLine(n++);   // muestra 5 y DESPUÉS suma → n = 6
Console.WriteLine(++n);   // suma ANTES y muestra 7
// <<< FIN 03_incremento_decremento.cs


// ====================================================================================
// >>> ARCHIVO: CSHARP/02_OPERADORES/04_comparacion.cs
// ====================================================================================
// Úsalos para: comparar dos valores y obtener true o false.

int edad = 20;

Console.WriteLine(edad == 20);   // Igual a: true
Console.WriteLine(edad != 18);   // Diferente de: true
Console.WriteLine(edad > 18);    // Mayor que: true
Console.WriteLine(edad < 25);    // Menor que: true
Console.WriteLine(edad >= 20);   // Mayor o igual: true
Console.WriteLine(edad <= 20);   // Menor o igual: true

// Cuidado: = asigna, == compara
// <<< FIN 04_comparacion.cs


// ====================================================================================
// >>> ARCHIVO: CSHARP/02_OPERADORES/05_logicos.cs
// ====================================================================================
// Úsalos para: combinar o negar condiciones.

bool esMayor = true;
bool tieneLicencia = false;

Console.WriteLine(esMayor && tieneLicencia);   // AND: false
Console.WriteLine(esMayor || tieneLicencia);   // OR: true
Console.WriteLine(!esMayor);                   // NOT: false
Console.WriteLine(esMayor ^ tieneLicencia);    // XOR: true (solo una es verdadera)

// AND: ambas condiciones deben ser verdaderas.
// OR:  al menos una condición debe ser verdadera.
// NOT: invierte el resultado lógico.

// Cortocircuito: && y || dejan de evaluar cuando ya conocen el resultado.
int divisor = 0;
bool seguro = divisor != 0 && 10 / divisor > 1;   // no divide entre cero
Console.WriteLine(seguro);

// Tabla de verdad
Console.WriteLine("A     B     A&&B  A||B");
foreach (bool p in new[] { true, false })
{
    foreach (bool q in new[] { true, false })
    {
        Console.WriteLine($"{p,-5} {q,-5} {p && q,-5} {p || q}");
    }
}
// <<< FIN 05_logicos.cs


// ====================================================================================
// >>> ARCHIVO: CSHARP/02_OPERADORES/06_null.cs
// ====================================================================================
// Úsalos para: controlar valores que pueden ser null.

string? nombre = null;

// ?? : valor alternativo si es null
string resultado = nombre ?? "Sin nombre";
Console.WriteLine(resultado);

// ??= : asigna solo si la variable es null
nombre ??= "Richy";
Console.WriteLine(nombre);

// ?. : acceso seguro (si es null, no falla y devuelve null)
string? otro = null;
Console.WriteLine(otro?.ToUpper() ?? "otro es null");
Console.WriteLine(nombre?.ToUpper());

// Tipos de valor que aceptan null: Tipo?
int? edad = null;
Console.WriteLine(edad.HasValue);              // False
Console.WriteLine(edad.GetValueOrDefault());   // 0
edad = 25;
Console.WriteLine(edad.Value);                 // 25

// ! : "sé que no es null" (úsalo con cuidado)
string seguro = nombre!;
Console.WriteLine(seguro.Length);
// <<< FIN 06_null.cs


// ====================================================================================
// >>> ARCHIVO: CSHARP/02_OPERADORES/07_tipo.cs
// ====================================================================================
// Úsalos para: comprobar o convertir tipos de datos.

object dato = "Hola";

// is: comprueba si un valor pertenece a un tipo
Console.WriteLine(dato is string);        // true
Console.WriteLine(dato is not int);       // true

// is con declaración: comprueba y convierte a la vez
if (dato is string texto)
{
    Console.WriteLine($"Es texto de {texto.Length} letras");
}

// as: intenta convertir; si no puede, devuelve null (no falla)
string? comoTexto = dato as string;
int? comoEntero = dato as int?;
Console.WriteLine(comoTexto);
Console.WriteLine(comoEntero.HasValue);   // False

// typeof / GetType / nameof
Console.WriteLine(typeof(int));           // System.Int32
Console.WriteLine(dato.GetType());        // System.String
Console.WriteLine(nameof(dato));          // "dato"
// <<< FIN 07_tipo.cs


// ====================================================================================
// >>> ARCHIVO: CSHARP/02_OPERADORES/08_bit_a_bit.cs
// ====================================================================================
// Úsalos para: trabajar directamente con los bits.

int n1 = 5;   // 0101
int n2 = 3;   // 0011

Console.WriteLine(n1 & n2);    // AND: 1   (0001)
Console.WriteLine(n1 | n2);    // OR:  7   (0111)
Console.WriteLine(n1 ^ n2);    // XOR: 6   (0110)
Console.WriteLine(~n1);        // NOT: -6
Console.WriteLine(n1 << 1);    // Desplazar izquierda: 10
Console.WriteLine(n1 >> 1);    // Desplazar derecha: 2

// Ver un número en binario
Console.WriteLine(Convert.ToString(n1, 2).PadLeft(4, '0'));   // 0101

// Uso típico: permisos (banderas)
const int LEER = 1, ESCRIBIR = 2, EJECUTAR = 4;
int permisos = LEER | ESCRIBIR;
Console.WriteLine((permisos & ESCRIBIR) != 0);   // true
Console.WriteLine((permisos & EJECUTAR) != 0);   // false
// <<< FIN 08_bit_a_bit.cs


// ====================================================================================
// >>> ARCHIVO: CSHARP/03_ESTRUCTURAS_CONTROL/01_if_else.cs
// ====================================================================================

int edadPersona = 20;

if (edadPersona >= 18)
{
    Console.WriteLine("Es mayor de edad");

    // Dentro de un bloque puedes usar:
    // - Entrada / salida de datos
    // - Variables y operaciones
    // - Otros if / switch / bucles
    // - Llamadas a métodos
}
else if (edadPersona >= 13)
{
    Console.WriteLine("Es adolescente");
}
else
{
    Console.WriteLine("Es menor de edad");
}

// Condiciones combinadas
int nota = 85;
bool asistio = true;

if (nota >= 70 && asistio)
{
    Console.WriteLine("Aprobado");
}

// if anidado
if (nota >= 60)
{
    if (nota >= 90)
        Console.WriteLine("Excelente");
    else
        Console.WriteLine("Aceptable");
}
// <<< FIN 01_if_else.cs


// ====================================================================================
// >>> ARCHIVO: CSHARP/03_ESTRUCTURAS_CONTROL/02_switch.cs
// ====================================================================================

int dia = 3;

switch (dia)
{
    case 1:
        Console.WriteLine("Lunes");
        break;
    case 2:
        Console.WriteLine("Martes");
        break;
    case 3:
        Console.WriteLine("Miércoles");
        break;
    case 4:
        Console.WriteLine("Jueves");
        break;
    case 5:
        Console.WriteLine("Viernes");
        break;
    case 6:
    case 7:                                  // varios casos, mismo resultado
        Console.WriteLine("Fin de semana");
        break;
    default:
        Console.WriteLine("Día inválido");
        break;
}

// switch con texto
string opcion = "guardar";
switch (opcion)
{
    case "abrir":
        Console.WriteLine("Abriendo...");
        break;
    case "guardar":
        Console.WriteLine("Guardando...");
        break;
    default:
        Console.WriteLine("Opción desconocida");
        break;
}
// <<< FIN 02_switch.cs


// ====================================================================================
// >>> ARCHIVO: CSHARP/03_ESTRUCTURAS_CONTROL/03_switch_expression_patrones.cs
// ====================================================================================

// Switch expression: devuelve un valor (más corto y moderno)
int diaSemana = 3;
string nombreDia = diaSemana switch
{
    1 => "Lunes",
    2 => "Martes",
    3 => "Miércoles",
    4 => "Jueves",
    5 => "Viernes",
    6 or 7 => "Fin de semana",
    _ => "Día inválido"                      // _ equivale a default
};
Console.WriteLine(nombreDia);

// Patrones relacionales
int nota = 87;
string letra = nota switch
{
    >= 90 => "A",
    >= 80 => "B",
    >= 70 => "C",
    >= 60 => "D",
    _ => "F"
};
Console.WriteLine(letra);

// Patrones con rangos y "and"
int temperatura = 25;
string clima = temperatura switch
{
    < 0 => "Congelante",
    >= 0 and < 15 => "Frío",
    >= 15 and < 28 => "Agradable",
    _ => "Calor"
};
Console.WriteLine(clima);

// Patrón de tipo
object dato = 42;
string descripcion = dato switch
{
    int n when n > 0 => "Entero positivo",
    int => "Entero",
    string s => $"Texto: {s}",
    null => "Es null",
    _ => "Otro tipo"
};
Console.WriteLine(descripcion);
// <<< FIN 03_switch_expression_patrones.cs


// ====================================================================================
// >>> ARCHIVO: CSHARP/03_ESTRUCTURAS_CONTROL/04_operador_ternario.cs
// ====================================================================================
// Úsalo para: elegir un valor entre dos opciones.
// Sintaxis: condición ? valor_si_verdadero : valor_si_falso

int edad = 20;
string mensajeEdad = (edad >= 18) ? "Mayor de edad" : "Menor de edad";
Console.WriteLine(mensajeEdad);

// Ternario anidado (no abuses, se vuelve difícil de leer)
int nota = 75;
string estado = nota >= 90 ? "Excelente" : nota >= 70 ? "Aprobado" : "Reprobado";
Console.WriteLine(estado);
// <<< FIN 04_operador_ternario.cs


// ====================================================================================
// >>> ARCHIVO: CSHARP/03_ESTRUCTURAS_CONTROL/05_for.cs
// ====================================================================================
// Úsalo cuando SABES cuántas veces repetir.
// Sintaxis: for (inicio; condición; incremento)

for (int i = 1; i <= 5; i++)
{
    Console.WriteLine(i);

    // Dentro puedes usar: entrada/salida, if/switch, otros bucles, métodos...
}

// Cuenta regresiva
for (int i = 10; i >= 0; i -= 2)
{
    Console.Write($"{i} ");
}
Console.WriteLine();

// Bucles anidados: tabla de multiplicar
for (int fila = 1; fila <= 3; fila++)
{
    for (int col = 1; col <= 5; col++)
    {
        Console.Write($"{fila * col,4}");
    }
    Console.WriteLine();
}

// Suma acumulada
int suma = 0;
for (int i = 1; i <= 100; i++)
{
    suma += i;
}
Console.WriteLine($"Suma 1..100 = {suma}");   // 5050
// <<< FIN 05_for.cs


// ====================================================================================
// >>> ARCHIVO: CSHARP/03_ESTRUCTURAS_CONTROL/06_while.cs
// ====================================================================================
// Úsalo cuando NO sabes cuántas veces repetir: se evalúa la condición ANTES.

int j = 1;

while (j <= 5)
{
    Console.WriteLine(j);
    j++;                       // ¡no olvides cambiar la condición o será infinito!
}

// Ejemplo: pedir un número válido
int numero;
Console.Write("Escribe un número mayor a 0: ");
while (!int.TryParse(Console.ReadLine(), out numero) || numero <= 0)
{
    Console.Write("Inválido. Intenta otra vez: ");
}
Console.WriteLine($"Número correcto: {numero}");
// <<< FIN 06_while.cs


// ====================================================================================
// >>> ARCHIVO: CSHARP/03_ESTRUCTURAS_CONTROL/07_do_while.cs
// ====================================================================================
// Se ejecuta AL MENOS UNA VEZ: la condición se evalúa DESPUÉS.

int k = 1;

do
{
    Console.WriteLine(k);
    k++;
} while (k <= 5);

// Ejemplo clásico: menú
string? opcion;
do
{
    Console.WriteLine("\n1. Saludar");
    Console.WriteLine("2. Despedir");
    Console.WriteLine("0. Salir");
    Console.Write("Elige: ");
    opcion = Console.ReadLine();

    switch (opcion)
    {
        case "1": Console.WriteLine("¡Hola!"); break;
        case "2": Console.WriteLine("¡Adiós!"); break;
        case "0": Console.WriteLine("Saliendo..."); break;
        default: Console.WriteLine("Opción inválida"); break;
    }
} while (opcion != "0");
// <<< FIN 07_do_while.cs


// ====================================================================================
// >>> ARCHIVO: CSHARP/03_ESTRUCTURAS_CONTROL/08_foreach.cs
// ====================================================================================
// Úsalo para: recorrer TODOS los elementos de una colección (solo lectura).

string[] nombres = { "Ana", "Luis", "María", "Carlos" };

foreach (string nombre in nombres)
{
    Console.WriteLine(nombre);

    // Dentro puedes usar: if, métodos, otras estructuras...
}

// Con una lista
List<int> numeros = new() { 10, 20, 30 };
int total = 0;
foreach (int n in numeros)
{
    total += n;
}
Console.WriteLine($"Total: {total}");

// Con índice (cuando lo necesitas, usa for)
for (int i = 0; i < nombres.Length; i++)
{
    Console.WriteLine($"{i + 1}. {nombres[i]}");
}

// NOTA: no puedes modificar la variable del foreach ni la colección mientras la recorres.
// <<< FIN 08_foreach.cs


// ====================================================================================
// >>> ARCHIVO: CSHARP/03_ESTRUCTURAS_CONTROL/09_control_flujo.cs
// ====================================================================================

// break     → Sale completamente de un ciclo o switch
// continue  → Salta a la siguiente iteración del ciclo
// return    → Sale del método actual
// goto      → Salta a una etiqueta (poco recomendado)

for (int i = 1; i <= 10; i++)
{
    if (i == 5)
        continue;          // Salta el 5

    if (i == 8)
        break;             // Sale del ciclo al llegar a 8

    Console.WriteLine(i);
}

// break solo sale del bucle MÁS INTERNO. Para salir de ambos, usa una bandera:
bool encontrado = false;
for (int fila = 0; fila < 3 && !encontrado; fila++)
{
    for (int col = 0; col < 3; col++)
    {
        if (fila == 1 && col == 1)
        {
            Console.WriteLine($"Encontrado en {fila},{col}");
            encontrado = true;
            break;
        }
    }
}

// Ejemplo de return: sale del método
static void Verificar(int valor)
{
    if (valor < 0)
    {
        Console.WriteLine("Negativo, salgo del método");
        return;
    }
    Console.WriteLine("Positivo");
}

Verificar(-1);
Verificar(5);
// <<< FIN 09_control_flujo.cs


// ====================================================================================
// >>> ARCHIVO: CSHARP/04_EXCEPCIONES/01_try_catch_finally.cs
// ====================================================================================

try
{
    // Código que puede generar error
    Console.Write("Escribe un número: ");
    int numero = int.Parse(Console.ReadLine()!);
    Console.WriteLine($"Número ingresado: {numero}");

    int resultado = 100 / numero;
    Console.WriteLine($"100 / {numero} = {resultado}");
}
catch (FormatException)
{
    Console.WriteLine("Error: Debes ingresar un número válido.");
}
catch (DivideByZeroException)
{
    Console.WriteLine("Error: No se puede dividir entre cero.");
}
catch (Exception ex)                      // captura cualquier otro error (va al final)
{
    Console.WriteLine($"Ocurrió un error: {ex.Message}");
}
finally
{
    // Este bloque SIEMPRE se ejecuta (con o sin error)
    Console.WriteLine("Fin del bloque try-catch.");
}

// Excepciones comunes:
//  FormatException, DivideByZeroException, NullReferenceException,
//  IndexOutOfRangeException, ArgumentException, InvalidOperationException,
//  FileNotFoundException, KeyNotFoundException
// <<< FIN 01_try_catch_finally.cs


// ====================================================================================
// >>> ARCHIVO: CSHARP/04_EXCEPCIONES/02_throw_personalizadas.cs
// ====================================================================================

// throw: lanzar una excepción tú mismo
static void SetEdad(int edad)
{
    if (edad < 0 || edad > 120)
        throw new ArgumentOutOfRangeException(nameof(edad), "La edad debe estar entre 0 y 120.");

    Console.WriteLine($"Edad válida: {edad}");
}

// catch con filtro (when)
try
{
    SetEdad(150);
}
catch (ArgumentOutOfRangeException ex) when (ex.ParamName == "edad")
{
    Console.WriteLine($"Error de edad: {ex.Message}");
}

// Excepción personalizada
try
{
    var cuenta = new Cuenta { Saldo = 100 };
    cuenta.Retirar(500);
}
catch (SaldoInsuficienteException ex)
{
    Console.WriteLine($"{ex.Message} (Faltan {ex.Faltante})");
}

// Relanzar la excepción conservando la traza: usa "throw;" (no "throw ex;")
try
{
    try
    {
        int.Parse("abc");
    }
    catch (FormatException)
    {
        Console.WriteLine("Registrando el error y relanzando...");
        throw;
    }
}
catch (Exception ex)
{
    Console.WriteLine($"Capturada arriba: {ex.GetType().Name}");
}

// ---- Tipos al final del archivo ----
class SaldoInsuficienteException : Exception
{
    public decimal Faltante { get; }

    public SaldoInsuficienteException(decimal faltante)
        : base("Saldo insuficiente.")
    {
        Faltante = faltante;
    }
}

class Cuenta
{
    public decimal Saldo { get; set; }

    public void Retirar(decimal monto)
    {
        if (monto > Saldo)
            throw new SaldoInsuficienteException(monto - Saldo);

        Saldo -= monto;
    }
}
// <<< FIN 02_throw_personalizadas.cs


// ####################################################################################
// FIN DE LA PARTE 1
// Siguiente: PARTE 2 → 05_METODOS_FUNCIONES y 06_ESTRUCTURAS_DATOS
// ####################################################################################