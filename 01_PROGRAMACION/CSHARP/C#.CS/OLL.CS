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


// ==================================================
// BLOQUE 2: OPERADORES
// ==================================================

// --------------------------------------------------
// 1. OPERADORES ARITMÉTICOS
// Úsalos para: realizar cálculos matemáticos.
// --------------------------------------------------
int a = 10, b = 3;
Console.WriteLine(a + b); // Suma: 13
Console.WriteLine(a - b); // Resta: 7
Console.WriteLine(a * b); // Multiplicación: 30
Console.WriteLine(a / b); // División: 3
Console.WriteLine(a % b); // Módulo: 1

// División decimal
double division = 10.0 / 3.0;
Console.WriteLine(division); // 3.333...

// --------------------------------------------------
// 2. OPERADORES DE ASIGNACIÓN
// Úsalos para: asignar o actualizar el valor de variables.
// --------------------------------------------------
int x = 10;// Asignación: x = 10
x += 5;  // x = 15
x -= 3;  // x = 12
x *= 2;  // x = 24
x /= 4;  // x = 6
x %= 4;   // x = 2

// Otros operadores de asignación
int y = 5;
y &= 3;   // AND a nivel de bits
y |= 2;   // OR a nivel de bits
y ^= 1;   // XOR a nivel de bits
y <<= 1;  // Desplazamiento a la izquierda
y >>= 1;  // Desplazamiento a la derecha


// --------------------------------------------------
// 3. OPERADORES DE INCREMENTO Y DECREMENTO
// Úsalos para: aumentar o disminuir el valor de una variable en 1.
// --------------------------------------------------
int contador = 5;
contador++;        // contador = 6  (post-incremento)
++contador;        // contador = 7  (pre-incremento)
contador--;        // contador = 6
--contador;        // contador = 5

// --------------------------------------------------
// 4. OPERADORES RELACIONALES O DE COMPARACIÓN
// Úsalos para: comparar dos valores y obtener true o false.
// --------------------------------------------------
int edad = 20;

Console.WriteLine(edad == 20); // Igual a: true
Console.WriteLine(edad != 18); // Diferente de: true
Console.WriteLine(edad > 18);  // Mayor que: true
Console.WriteLine(edad < 25);  // Menor que: true
Console.WriteLine(edad >= 20); // Mayor o igual: true
Console.WriteLine(edad <= 20); // Menor o igual: true

// --------------------------------------------------
// 5. OPERADORES LÓGICOS
// Úsalos para: combinar o negar condiciones.
// --------------------------------------------------

bool esMayor = true;
bool tieneLicencia = false;

Console.WriteLine(esMayor && tieneLicencia); // AND: false
Console.WriteLine(esMayor || tieneLicencia); // OR: true
Console.WriteLine(!esMayor);                 // NOT: false

// AND: ambas condiciones deben ser verdaderas.
// OR: al menos una condición debe ser verdadera.
// NOT: invierte el resultado lógico.

// --------------------------------------------------
// 6. OPERADOR TERNARIO
// Úsalo para: elegir un valor entre dos opciones.
// --------------------------------------------------
// sintaxis: condición ? valor_si_verdadero : valor_si_falso
string mensajeEdad = (edad >= 18) ? "Mayor de edad" : "Menor de edad";
Console.WriteLine(mensajeEdad);

// #######################################################################
// #######################################################################
// #######################################################################
// --------------------------------------------------
// 7. OPERADOR NULL (VALORES NULOS)
// Úsalos para: controlar valores que pueden ser null.
// --------------------------------------------------

string? nombre = null;

// Operador ?? : valor alternativo si es null.
string resultado = nombre ?? "Sin nombre";

Console.WriteLine(resultado);

// Operador ??= : asigna solo si la variable es null.
nombre ??= "Richy";

Console.WriteLine(nombre);

// Operador ?. : acceso seguro si no es null.
Console.WriteLine(nombre?.ToUpper());


// --------------------------------------------------
// 8. OPERADOR DE TIPO
// Úsalo para: comprobar o convertir tipos de datos.
// --------------------------------------------------

object dato = "Hola";

// is: comprueba si un valor pertenece a un tipo.
Console.WriteLine(dato is string); // true

// as: intenta convertir a un tipo compatible.
string? texto = dato as string;

Console.WriteLine(texto);


// --------------------------------------------------
// 9. OPERADORES BIT A BIT
// Úsalos para: trabajar directamente con los bits.
// --------------------------------------------------

int n1 = 5; // 0101
int n2 = 3; // 0011

Console.WriteLine(n1 & n2);  // AND: 1
Console.WriteLine(n1 | n2);  // OR: 7
Console.WriteLine(n1 ^ n2);  // XOR: 6
Console.WriteLine(~n1);      // NOT: -6
Console.WriteLine(n1 << 1);  // Desplazar izquierda: 10
Console.WriteLine(n1 >> 1);  // Desplazar derecha: 2

//################################################################################################

// ==================================================
// BLOQUE 3: ESTRUCTURAS CONDICIONALES
// ==================================================

// --------------------------------------------------
// IF / ELSE IF / ELSE
// --------------------------------------------------
int edadPersona = 20;

if (edadPersona >= 18) // Condición principal
{
    Console.WriteLine("Es mayor de edad");

    // INSTRUCCIONES:
    // - Entrada de datos: Console.ReadLine()
    // - Salida de datos: Console.WriteLine()
    // - Variables y constantes
    // - Operaciones y expresiones
    // - IF / ELSE / SWITCH
    // - FOR / WHILE / DO WHILE
    // - Llamadas a métodos
    // - Otros bloques o estructuras de código
}
else if (edadPersona >= 13)
{
    Console.WriteLine("Es adolescente");
}
else
{
    Console.WriteLine("Es menor de edad");
}

// --------------------------------------------------
// SWITCH
// --------------------------------------------------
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
        Console.WriteLine("Sábado");
        break;
    case 7:
        Console.WriteLine("Domingo");
        break;
    default:
        Console.WriteLine("Día inválido");
        break;
}


// ==================================================
// BLOQUE 4: ESTRUCTURAS DE REPETICIÓN
// ==================================================

// --------------------------------------------------
// FOR
// --------------------------------------------------
for (int i = 1; i <= 5; i++)
{
    Console.WriteLine(i);

    // INSTRUCCIONES:
    // - Entrada de datos: Console.ReadLine()
    // - Salida de datos: Console.WriteLine()
    // - Variables y constantes
    // - Operaciones y expresiones
    // - IF / ELSE / SWITCH
    // - FOR / WHILE / DO WHILE
    // - Llamadas a métodos
    // - Otros bloques o estructuras de código
}

// --------------------------------------------------
// WHILE
// --------------------------------------------------
int j = 1;

while (j <= 5)
{
    Console.WriteLine(j);

    // INSTRUCCIONES: (mismas que arriba)

    j++;
}

// --------------------------------------------------
// DO-WHILE
// --------------------------------------------------
int k = 1;

do
{
    Console.WriteLine(k);

    // INSTRUCCIONES: (mismas que arriba)

    k++;

} while (k <= 5);

// --------------------------------------------------
// FOREACH
// --------------------------------------------------
string[] nombres = { "Ana", "Luis", "María", "Carlos" };

foreach (string nombre in nombres)
{
    Console.WriteLine(nombre);

    // INSTRUCCIONES: (mismas que arriba)
}


// ==================================================
// BLOQUE 5: CONTROL DE FLUJO
// ==================================================

// break     → Sale completamente de un ciclo o switch
// continue  → Salta a la siguiente iteración del ciclo
// return    → Sale del método actual
// goto      → Salta a una etiqueta (poco recomendado)

for (int i = 1; i <= 10; i++)
{
    if (i == 5)
        continue;       // Salta el 5

    if (i == 8)
        break;          // Sale del ciclo al llegar a 8

    Console.WriteLine(i);
}


// ==================================================
// BLOQUE 6: MANEJO DE EXCEPCIONES
// ==================================================

try
{
    // Código que puede generar error
    int numero = int.Parse(Console.ReadLine());
    Console.WriteLine($"Número ingresado: {numero}");
}
catch (FormatException)
{
    Console.WriteLine("Error: Debes ingresar un número válido.");
}
catch (Exception ex)
{
    Console.WriteLine($"Ocurrió un error: {ex.Message}");
}
finally
{
    // Este bloque siempre se ejecuta
    Console.WriteLine("Fin del bloque try-catch.");
}


// ==================================================
// BLOQUE 7: MÉTODOS Y FUNCIONES
// ==================================================

// --------------------------------------------------
// 1. MÉTODO SIN RETORNO Y SIN PARÁMETROS
// Úsalo para: ejecutar instrucciones sin recibir datos.
// --------------------------------------------------

static void Saludar()
{
    Console.WriteLine("¡Hola!");
}

// Llamada:
Saludar();


// --------------------------------------------------
// 2. MÉTODO CON PARÁMETROS
// Úsalo para: recibir información desde fuera.
// --------------------------------------------------

static void SaludarPersona(string nombre)
{
    Console.WriteLine($"Hola, {nombre}");
}

// Llamada:
SaludarPersona("Richy");


// --------------------------------------------------
// 3. MÉTODO CON RETORNO
// Úsalo para: devolver un resultado.
// --------------------------------------------------

static int Sumar(int num1, int num2)
{
    return num1 + num2;
}

// Llamada:
int resultado = Sumar(10, 5);
Console.WriteLine(resultado);


// --------------------------------------------------
// 4. MÉTODO CON RETORNO Y PARÁMETROS
// Úsalo para: recibir datos y devolver un resultado.
// --------------------------------------------------

static string ObtenerSaludo(string nombre, int edad)
{
    return $"Hola {nombre}, tienes {edad} años.";
}

// Llamada:
string mensaje = ObtenerSaludo("Richy", 34);
Console.WriteLine(mensaje);


// --------------------------------------------------
// 5. SOBRECARGA DE MÉTODOS
// Úsala para: tener varios métodos con el mismo nombre,
// pero con diferentes parámetros.
// --------------------------------------------------

static int Calcular(int a, int b)
{
    return a + b;
}

static double Calcular(double a, double b)
{
    return a + b;
}

static int Calcular(int a, int b, int c)
{
    return a + b + c;
}

// Llamadas:
Console.WriteLine(Calcular(5, 3));
Console.WriteLine(Calcular(5.5, 2.5));
Console.WriteLine(Calcular(2, 3, 4));


// --------------------------------------------------
// 6. PARÁMETROS OPCIONALES
// Úsalos para: permitir que un parámetro tenga
// un valor predeterminado.
// --------------------------------------------------

static void Registrar(string nombre, int edad = 18)
{
    Console.WriteLine($"{nombre} - {edad}");
}

// Llamadas:
Registrar("Ana");
Registrar("Luis", 25);


// --------------------------------------------------
// 7. PARÁMETROS NOMBRADOS
// Úsalos para: indicar explícitamente qué valor
// corresponde a cada parámetro.
// --------------------------------------------------

static void MostrarDatos(string nombre, int edad)
{
    Console.WriteLine($"{nombre} - {edad}");
}

// Llamada:
MostrarDatos(edad: 30, nombre: "Carlos");


// --------------------------------------------------
// 8. PARÁMETRO REF
// Úsalo para: permitir que un método modifique
// directamente una variable existente.
// --------------------------------------------------

static void Aumentar(ref int numero)
{
    numero += 10;
}

// Llamada:
int cantidad = 5;
Aumentar(ref cantidad);
Console.WriteLine(cantidad); // 15


// --------------------------------------------------
// 9. PARÁMETRO OUT
// Úsalo para: devolver un valor adicional mediante
// un parámetro.
// --------------------------------------------------

static void ObtenerResultado(out int resultado)
{
    resultado = 100;
}

// Llamada:
ObtenerResultado(out int valor);
Console.WriteLine(valor);


// --------------------------------------------------
// 10. PARÁMETRO IN
// Úsalo para: recibir un valor sin permitir
// modificarlo dentro del método.
// --------------------------------------------------

static void MostrarNumero(in int numero)
{
    Console.WriteLine(numero);
}

// Llamada:
int numeroFijo = 50;
MostrarNumero(in numeroFijo);


// --------------------------------------------------
// 11. PARÁMETRO PARAMS
// Úsalo para: recibir una cantidad variable de valores.
// --------------------------------------------------

static int SumarVarios(params int[] numeros)
{
    int total = 0;

    foreach (int numero in numeros)
    {
        total += numero;
    }

    return total;
}

// Llamada:
Console.WriteLine(SumarVarios(1, 2, 3, 4, 5));


// --------------------------------------------------
// 12. MÉTODOS EXPRESIÓN (EXPRESSION-BODIED)
// Úsalos para: escribir métodos sencillos en una línea.
// --------------------------------------------------

static int Multiplicar(int a, int b) => a * b;

static void Mostrar(string texto) => Console.WriteLine(texto);

// Llamadas:
Console.WriteLine(Multiplicar(5, 4));
Mostrar("Hola");


// --------------------------------------------------
// 13. MÉTODOS GENÉRICOS
// Úsalos para: trabajar con diferentes tipos de datos.
// --------------------------------------------------

static void MostrarDato<T>(T dato)
{
    Console.WriteLine(dato);
}

// Llamadas:
MostrarDato<int>(100);
MostrarDato<string>("Richy");
MostrarDato<double>(10.5);


// --------------------------------------------------
// 14. RECURSIVIDAD
// Úsala para: hacer que un método se llame a sí mismo.
// --------------------------------------------------

static int Factorial(int numero)
{
    if (numero <= 1)
    {
        return 1;
    }

    return numero * Factorial(numero - 1);
}

// Llamada:
Console.WriteLine(Factorial(5)); // 120


// --------------------------------------------------
// 15. FUNCIONES LAMBDA
// Úsalas para: crear funciones anónimas y expresiones
// cortas que se pueden almacenar o pasar como argumento.
// --------------------------------------------------

Func<int, int, int> sumar = (a, b) => a + b;

Action<string> saludar = nombre =>
    Console.WriteLine($"Hola {nombre}");

Console.WriteLine(sumar(10, 5));
saludar("Richy");


// --------------------------------------------------
// 16. DELEGADOS
// Úsalos para: guardar una referencia a un método.
// --------------------------------------------------

delegate int Operacion(int a, int b);

static int Restar(int a, int b)
{
    return a - b;
}

// Llamada:
Operacion operacion = Restar;
Console.WriteLine(operacion(10, 3));


// --------------------------------------------------
// 17. FUNCIONES ASÍNCRONAS
// Úsalas para: ejecutar operaciones que pueden
// tardar sin bloquear el flujo normal del programa.
// --------------------------------------------------

static async Task<string> ObtenerMensajeAsync()
{
    await Task.Delay(1000);

    return "Operación terminada";
}

// Llamada desde un método async:
string respuesta = await ObtenerMensajeAsync();
Console.WriteLine(respuesta);

// ==================================================
// BLOQUE 8: ESTRUCTURAS DE DATOS
// ==================================================

// --------------------------------------------------
// 1. ARRAYS (ARREGLOS)
// Úsalos para: almacenar varios elementos
// del mismo tipo y tamaño fijo.
// --------------------------------------------------

int[] numeros = { 10, 20, 30, 40, 50 };

Console.WriteLine(numeros[0]); // 10
Console.WriteLine(numeros[2]); // 30

numeros[0] = 100; // Modificar elemento

Console.WriteLine(numeros.Length); // Cantidad


// --------------------------------------------------
// 2. ARRAY DE UNA DIMENSIÓN
// Úsalo para: almacenar datos en una secuencia.
// --------------------------------------------------

string[] frutas = new string[3];

frutas[0] = "Manzana";
frutas[1] = "Banana";
frutas[2] = "Naranja";

foreach (string fruta in frutas)
{
    Console.WriteLine(fruta);
}


// --------------------------------------------------
// 3. ARRAYS MULTIDIMENSIONALES (MATRICES)
// Úsalos para: organizar datos en filas y columnas.
// --------------------------------------------------

int[,] matriz =
{
    { 1, 2, 3 },
    { 4, 5, 6 }
};

Console.WriteLine(matriz[0, 1]); // 2

Console.WriteLine(matriz.GetLength(0)); // Filas
Console.WriteLine(matriz.GetLength(1)); // Columnas


// --------------------------------------------------
// 4. ARRAYS IRREGULARES (JAGGED ARRAYS)
// Úsalos para: almacenar filas con diferentes tamaños.
// --------------------------------------------------

int[][] grupos =
{
    new int[] { 1, 2 },
    new int[] { 3, 4, 5 },
    new int[] { 6 }
};

Console.WriteLine(grupos[1][2]); // 5


// --------------------------------------------------
// 5. LISTAS (LIST)
// Úsalas para: almacenar elementos y modificar
// dinámicamente la cantidad de elementos.
// --------------------------------------------------

List<string> nombres = new List<string>();

nombres.Add("Pedro");
nombres.Add("Ana");
nombres.Add("Luis");

nombres.Remove("Ana");

Console.WriteLine(nombres[0]);
Console.WriteLine(nombres.Count);


// --------------------------------------------------
// 6. MÉTODOS PRINCIPALES DE LIST
// Úsalos para: agregar, eliminar, buscar y ordenar.
// --------------------------------------------------

List<int> valores = new List<int>
{
    30, 10, 50, 20
};

valores.Add(40);          // Agregar
valores.Remove(10);       // Eliminar por valor
valores.RemoveAt(0);      // Eliminar por posición
valores.Contains(50);     // Comprobar existencia
valores.IndexOf(50);      // Buscar posición
valores.Sort();           // Ordenar ascendente
valores.Reverse();        // Invertir orden
valores.Clear();          // Vaciar lista


// --------------------------------------------------
// 7. DICCIONARIOS (DICTIONARY)
// Úsalos para: almacenar pares de clave y valor.
// --------------------------------------------------

Dictionary<string, int> edades =
    new Dictionary<string, int>();

edades.Add("Carlos", 25);
edades.Add("María", 30);

Console.WriteLine(edades["Carlos"]);


// --------------------------------------------------
// 8. OPERACIONES DE DICTIONARY
// Úsalas para: consultar, modificar y eliminar
// elementos mediante una clave.
// --------------------------------------------------

edades["Carlos"] = 26; // Modificar

edades.ContainsKey("María"); // Buscar clave

edades.Remove("María"); // Eliminar

if (edades.TryGetValue("Carlos", out int edad))
{
    Console.WriteLine(edad);
}


// --------------------------------------------------
// 9. HASHSET
// Úsalo para: almacenar elementos únicos,
// evitando duplicados.
// --------------------------------------------------

HashSet<int> conjunto = new HashSet<int>();

conjunto.Add(10);
conjunto.Add(20);
conjunto.Add(10); // No agrega duplicado

Console.WriteLine(conjunto.Count); // 2

conjunto.Contains(20); // Comprobar existencia

conjunto.Remove(10); // Eliminar


// --------------------------------------------------
// 10. QUEUE (COLA)
// Úsala para: manejar elementos con orden FIFO.
// Primero en entrar, primero en salir.
// --------------------------------------------------

Queue<string> cola = new Queue<string>();

cola.Enqueue("Ana");  // Agregar
cola.Enqueue("Luis");
cola.Enqueue("Pedro");

Console.WriteLine(cola.Peek()); // Consultar primero

Console.WriteLine(cola.Dequeue()); // Extraer primero


// --------------------------------------------------
// 11. STACK (PILA)
// Úsala para: manejar elementos con orden LIFO.
// Último en entrar, primero en salir.
// --------------------------------------------------

Stack<int> pila = new Stack<int>();

pila.Push(10); // Agregar
pila.Push(20);
pila.Push(30);

Console.WriteLine(pila.Peek()); // Consultar cima

Console.WriteLine(pila.Pop()); // Extraer cima


// --------------------------------------------------
// 12. ITERAR ESTRUCTURAS DE DATOS
// Úsalo para: recorrer los elementos de una colección.
// --------------------------------------------------

List<string> ciudades = new List<string>
{
    "Santo Domingo",
    "Santiago",
    "La Romana"
};

foreach (string ciudad in ciudades)
{
    Console.WriteLine(ciudad);
}


// --------------------------------------------------
// 13. ORDENAR Y FILTRAR CON LINQ
// Úsalo para: consultar, filtrar y transformar colecciones.
// --------------------------------------------------

List<int> edadesPersonas =
    new List<int> { 15, 20, 30, 12, 25 };

// Filtrar
var mayores = edadesPersonas
    .Where(edad => edad >= 18);

// Ordenar
var ordenados = edadesPersonas
    .OrderBy(edad => edad);

// Transformar
var duplicados = edadesPersonas
    .Select(edad => edad * 2);

foreach (int edad in mayores)
{
    Console.WriteLine(edad);
}


// --------------------------------------------------
// 14. CONVERTIR COLECCIONES
// Úsalo para: transformar una colección en otra.
// --------------------------------------------------

int[] array = edadesPersonas.ToArray();

List<int> nuevaLista = array.ToList();

// ==================================================
// BLOQUE 9: PROGRAMACIÓN ORIENTADA A OBJETOS (POO)
// ==================================================

/*
class Persona
{
    // Atributos / Propiedades
    public string Nombre { get; set; }
    public int Edad { get; set; }

    // Constructor
    public Persona(string nombre, int edad)
    {
        Nombre = nombre;
        Edad = edad;
    }

    // Métodos
    public void Presentarse()
    {
        Console.WriteLine($"Hola, soy {Nombre} y tengo {Edad} años.");
    }
}
*/


// ==================================================
// BLOQUE 9: PROGRAMACIÓN ORIENTADA A OBJETOS (POO)
// ==================================================


// --------------------------------------------------
// 1. CLASES Y OBJETOS
// Úsalos para: definir modelos y crear elementos a partir de ellos.
// --------------------------------------------------

// Clase: plantilla o modelo.
class Persona
{
    public string nombre = "Richy";
    public int edad = 34;

    public void Saludar()
    {
        Console.WriteLine($"Hola, soy {nombre}");
    }
}

// Objeto: instancia de una clase.
Persona persona1 = new Persona();

Console.WriteLine(persona1.nombre);
Console.WriteLine(persona1.edad);

persona1.Saludar();


// --------------------------------------------------
// 2. ATRIBUTOS Y PROPIEDADES
// Úsalos para: almacenar y administrar información de los objetos.
// --------------------------------------------------

class Producto
{
    // Campo o atributo.
    public string nombre = "Laptop";

    // Propiedades.
    public decimal Precio { get; set; }
    public int Stock { get; set; }
}

// Crear objeto.
Producto producto1 = new Producto();

producto1.Precio = 25000;
producto1.Stock = 10;

Console.WriteLine(producto1.nombre);
Console.WriteLine(producto1.Precio);
Console.WriteLine(producto1.Stock);


// --------------------------------------------------
// 3. MÉTODOS
// Úsalos para: definir las acciones o comportamientos de un objeto.
// --------------------------------------------------

class Calculadora
{
    public int Sumar(int a, int b)
    {
        return a + b;
    }

    public void MostrarMensaje()
    {
        Console.WriteLine("Calculando...");
    }
}

Calculadora calculadora = new Calculadora();

int resultado = calculadora.Sumar(10, 5);

Console.WriteLine(resultado);
calculadora.MostrarMensaje();


// --------------------------------------------------
// 4. CONSTRUCTORES
// Úsalos para: inicializar objetos al momento de crearlos.
// --------------------------------------------------

class Estudiante
{
    public string Nombre { get; set; }
    public int Edad { get; set; }

    // Constructor.
    public Estudiante(string nombre, int edad)
    {
        Nombre = nombre;
        Edad = edad;
    }
}

Estudiante estudiante1 = new Estudiante("Richy", 34);

Console.WriteLine(estudiante1.Nombre);
Console.WriteLine(estudiante1.Edad);


// --------------------------------------------------
// 5. ENCAPSULAMIENTO
// Úsalo para: proteger los datos y controlar cómo se modifican.
// --------------------------------------------------

class CuentaBancaria
{
    private decimal saldo;

    public decimal ConsultarSaldo()
    {
        return saldo;
    }

    public void Depositar(decimal cantidad)
    {
        if (cantidad > 0)
        {
            saldo += cantidad;
        }
    }

    public bool Retirar(decimal cantidad)
    {
        if (cantidad > 0 && cantidad <= saldo)
        {
            saldo -= cantidad;
            return true;
        }

        return false;
    }
}

CuentaBancaria cuenta = new CuentaBancaria();

cuenta.Depositar(1000);
cuenta.Retirar(200);

Console.WriteLine(cuenta.ConsultarSaldo());


// --------------------------------------------------
// 6. MODIFICADORES DE ACCESO
// Úsalos para: definir desde dónde se puede acceder a los miembros.
// --------------------------------------------------

class EjemploAcceso
{
    public string publico = "Accesible desde fuera";

    private string privado = "Solo dentro de la clase";

    protected string protegido = "Clase y clases derivadas";

    internal string interno = "Dentro del mismo ensamblado";

    protected internal string protegidoInterno = "Mismo ensamblado o clase derivada";

    private protected string privadoProtegido = "Clase derivada dentro del mismo ensamblado";
}


// --------------------------------------------------
// 7. HERENCIA
// Úsala para: reutilizar características de una clase base.
// --------------------------------------------------

class Animal
{
    public void Comer()
    {
        Console.WriteLine("El animal está comiendo");
    }
}

class Perro : Animal
{
    public void Ladrar()
    {
        Console.WriteLine("Guau guau");
    }
}

Perro perro = new Perro();

perro.Comer();
perro.Ladrar();


// --------------------------------------------------
// 8. POLIMORFISMO
// Úsalo para: permitir que distintos objetos respondan
// de manera diferente a una misma operación.
// --------------------------------------------------

class Figura
{
    public virtual void Dibujar()
    {
        Console.WriteLine("Dibujando figura");
    }
}

class Circulo : Figura
{
    public override void Dibujar()
    {
        Console.WriteLine("Dibujando círculo");
    }
}

class Cuadrado : Figura
{
    public override void Dibujar()
    {
        Console.WriteLine("Dibujando cuadrado");
    }
}

Figura figura1 = new Circulo();
Figura figura2 = new Cuadrado();

figura1.Dibujar();
figura2.Dibujar();


// --------------------------------------------------
// 9. ABSTRACCIÓN
// Úsala para: definir lo esencial y ocultar detalles internos.
// --------------------------------------------------

abstract class Vehiculo
{
    public abstract void Arrancar();

    public void Detener()
    {
        Console.WriteLine("Vehículo detenido");
    }
}

class Automovil : Vehiculo
{
    public override void Arrancar()
    {
        Console.WriteLine("Automóvil encendido");
    }
}

Automovil auto = new Automovil();

auto.Arrancar();
auto.Detener();


// --------------------------------------------------
// 10. INTERFACES
// Úsalas para: establecer contratos que las clases deben cumplir.
// --------------------------------------------------

interface INotificable
{
    void EnviarMensaje(string mensaje);
}

class Correo : INotificable
{
    public void EnviarMensaje(string mensaje)
    {
        Console.WriteLine($"Correo enviado: {mensaje}");
    }
}

INotificable notificacion = new Correo();

notificacion.EnviarMensaje("Hola Richy");


// --------------------------------------------------
// 11. SOBRECARGA DE MÉTODOS
// Úsala para: crear métodos con el mismo nombre
// pero diferentes parámetros.
// --------------------------------------------------

class Operaciones
{
    public int Sumar(int a, int b)
    {
        return a + b;
    }

    public int Sumar(int a, int b, int c)
    {
        return a + b + c;
    }

    public double Sumar(double a, double b)
    {
        return a + b;
    }
}

Operaciones operaciones = new Operaciones();

Console.WriteLine(operaciones.Sumar(2, 3));
Console.WriteLine(operaciones.Sumar(2, 3, 4));
Console.WriteLine(operaciones.Sumar(2.5, 3.5));


// --------------------------------------------------
// 12. CLASES Y MIEMBROS ESTÁTICOS (STATIC)
// Úsalos para: compartir miembros sin crear objetos.
// --------------------------------------------------

class Matematicas
{
    public static double PI = 3.14159;

    public static int Cuadrado(int numero)
    {
        return numero * numero;
    }
}

Console.WriteLine(Matematicas.PI);
Console.WriteLine(Matematicas.Cuadrado(5));


// --------------------------------------------------
// 13. CLASES SELLADAS (SEALED)
// Úsalas para: impedir que una clase sea heredada.
// --------------------------------------------------

sealed class Seguridad
{
    public void Verificar()
    {
        Console.WriteLine("Verificación realizada");
    }
}

Seguridad seguridad = new Seguridad();
seguridad.Verificar();


// --------------------------------------------------
// 14. CLASES PARCIALES (PARTIAL)
// Úsalas para: dividir una misma clase en varios archivos.
// --------------------------------------------------

partial class Usuario
{
    public string Nombre { get; set; } = "Richy";
}

partial class Usuario
{
    public void MostrarNombre()
    {
        Console.WriteLine(Nombre);
    }
}

Usuario usuario = new Usuario();
usuario.MostrarNombre();


// --------------------------------------------------
// 15. COMPOSICIÓN
// Úsala para: construir objetos utilizando otros objetos.
// --------------------------------------------------

class Motor
{
    public void Encender()
    {
        Console.WriteLine("Motor encendido");
    }
}

class Carro
{
    private Motor motor = new Motor();

    public void EncenderCarro()
    {
        motor.Encender();
        Console.WriteLine("Carro listo");
    }
}

Carro carro = new Carro();
carro.EncenderCarro();


// --------------------------------------------------
// 16. ENUMERACIONES (ENUM)
// Úsalas para: definir un conjunto limitado de opciones.
// --------------------------------------------------

enum EstadoPedido
{
    Pendiente,
    EnProceso,
    Enviado,
    Entregado,
    Cancelado
}

EstadoPedido estado = EstadoPedido.Pendiente;

Console.WriteLine(estado);


// --------------------------------------------------
// 17. RECORDS
// Úsalos para: representar datos con igualdad basada en valores.
// --------------------------------------------------

record Cliente(string Nombre, int Edad);

Cliente cliente1 = new Cliente("Richy", 34);
Cliente cliente2 = new Cliente("Richy", 34);

Console.WriteLine(cliente1.Nombre);
Console.WriteLine(cliente1 == cliente2); // true


// ==================================================
// FIN DEL BLOQUE 9: POO
// ==================================================
