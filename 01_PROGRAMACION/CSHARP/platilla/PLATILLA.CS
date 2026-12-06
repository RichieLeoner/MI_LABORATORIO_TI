// ==================================================================
// CONCATENACION DE VALORES - video(6)
// Este programa muestra cómo declarar diferentes tipos de variables
// y cómo imprimirlas en la consola
// ==================================================================

string minombre = "informationfig";  // Declara una variable de tipo string (texto)
int edad = 20;                       // Declara una variable de tipo entero
bool Activo = false;                 // Declara una variable booleana (verdadero/falso)
DateTime fecha = DateTime.Now;       // Declara una variable de fecha/hora con la fecha actual
float precio = 1.500f;               // Declara un número decimal con precisión simple (float)
decimal descuento = 10.50m;          // Declara un número decimal con alta precisión (ideal para dinero)
double descuento_2 = 10.50;          // Declara un número decimal con precisión doble

// Imprime cada variable en la consola
Console.WriteLine(minombre);
Console.WriteLine(edad);
edad = 50;                          // Cambia el valor de la variable edad
Console.WriteLine(edad);            // Imprime el nuevo valor
Console.WriteLine(fecha);
Console.WriteLine(descuento);
Console.WriteLine(precio);
Console.WriteLine(descuento_2);

// ==================================================================
// CONSTANTES - video(8)
// Este programa muestra la diferencia entre variables normales y constantes
// ==================================================================

var numero = 10.20;                 // Usa 'var' para declarar una variable con tipo inferido
Console.WriteLine(numero);
numero = 3000;                      // Cambia el valor de la variable
Console.WriteLine(numero);

const int numero2 = 150;            // Declara una CONSTANTE (no se puede cambiar después)
Console.WriteLine("valor de constante: " + numero2);  // Concatena texto con valor

// ==================================================================
// CASTING - video(9)
// Este programa muestra cómo convertir entre diferentes tipos de datos
// ==================================================================

// CASTING IMPLICITO (automático cuando no hay pérdida de precisión)
int valor = 200;
double total = valor;               // Conversión automática de int a double
Console.WriteLine("implicito: "+total);

// CASTING EXPLICITO (manual cuando puede haber pérdida de datos)
double precio = 500.23;
int descuento = (int)precio;        // Convierte double a int, pierde los decimales
Console.WriteLine("explicito: "+descuento);

// CASTING de char a int (obtiene el código ASCII)
char letra = 'A';
int codigoAsci = letra;             // Obtiene el valor ASCII de 'A' (65)
Console.WriteLine(codigoAsci);

// CONVERSION de string a int usando método
string palabra = "123456";
int numero = Convert.ToInt32(palabra);  // Convierte texto a número
Console.WriteLine(numero);

// ==================================================================
// OPERADORES ARITMETICOS - video(10)
// Este programa muestra operaciones matemáticas básicas
// ==================================================================

int valor1 = 90, valor2 = 70, valor3 = 10;  // Declara múltiples variables en una línea

// Operador de SUMA (+)
int total = valor1 + valor2;
Console.WriteLine("Total de la suma: " + total);
Console.WriteLine(valor1 + valor2);  // También se puede sumar directamente en Console.WriteLine

// Operador de RESTA (-)
int diferencia = valor1 - valor2;
Console.WriteLine("Total de la resta: " + diferencia);

// ==================================================================
// OPERADORES DE INCREMENTO Y DECREMENTO - video(12)
// Este programa muestra cómo aumentar o disminuir valores
// Nota: El código original estaba vacío, así que lo completo
// ==================================================================

int contador = 0;
contador++;        // Incrementa en 1 (ahora contador = 1)
contador--;        // Decrementa en 1 (ahora contador = 0)
++contador;        // Pre-incremento (primero incrementa, luego usa)
--contador;        // Pre-decremento (primero decrementa, luego usa)

// ==================================================================
// OPERADORES DE COMPARACION - video(13)
// Este programa muestra cómo comparar valores
// ==================================================================

int a=1, b=1;
string resultado;

// Operador MAYOR QUE (>)
resultado = (a > b)? "Sí" : "No";  // Operador ternario: si a>b entonces "Sí", sino "No"
Console.WriteLine(resultado);

// Operador MENOR QUE (<)
resultado = (a < b) ? "Sí" : "No";
Console.WriteLine(resultado);

// Operador IGUAL A (==)
resultado = (a == b) ? "Sí" : "No";
Console.WriteLine(resultado);

// Operador MAYOR O IGUAL A (>=)
resultado = (a >= b) ? "Sí" : "No";
Console.WriteLine(resultado);

// ==================================================================
// OPERADORES LOGICOS - AND, OR, NOT - video(14)
// Este programa muestra operaciones lógicas booleanas
// ==================================================================

int numero1 = 433, numero2 = 90, numero3 = 50;
bool resultado;

// Operador AND (&&) - Devuelve true solo si AMBAS condiciones son verdaderas
resultado = numero1 < numero2 && numero1 < numero3;  // false && false = false
Console.WriteLine(resultado);

// Operador OR (||) - Devuelve true si AL MENOS UNA condición es verdadera
resultado = numero1 < numero2 || numero1 < numero3;  // false || false = false
Console.WriteLine(resultado);

// Operador NOT (!) - Invierte el valor booleano
resultado = numero1 < numero2 || numero1 < numero3;  // false
Console.WriteLine(!resultado);  // !false = true

// ==================================================================
// CONDICIONALES - IF, ELSE - video(15)
// Este programa muestra estructuras de decisión condicional
// ==================================================================

Console.WriteLine("Nota final del alumno");
int nota = 40;

if (nota > 70)  // Si la nota es mayor a 70
{
    Console.WriteLine("Felicidades pasaste el examen con:" + nota);
}
else if (nota < 70 && nota > 50)  // Si la nota está entre 50 y 70
{
    Console.WriteLine("Debes repetir examen, sacaste: " + nota);
}
else  // Para cualquier otro caso (nota <= 50)
{
    Console.WriteLine("Has reprobado el examen, sacaste: " + nota);
}

// ==================================================================
// CONDICIONALES - SWITCH, CASE - video(16)
// Nota: El código original estaba vacío, así que lo completo
// ==================================================================

int diaSemana = 3;
string nombreDia;

switch (diaSemana)
{
    case 1:
        nombreDia = "Lunes";
        break;
    case 2:
        nombreDia = "Martes";
        break;
    case 3:
        nombreDia = "Miércoles";
        break;
    default:
        nombreDia = "Día no válido";
        break;
}
Console.WriteLine(nombreDia);

// ==================================================================
// CONDICIONALES - SWITCH EXPRESIONES - video(17)
// Versión moderna de switch (desde C# 8)
// ==================================================================

int nota = 64;
string resultado = nota switch  // switch como expresión (devuelve un valor)
{
    >= 80 => "Pasaste el examen",      // Si nota >= 80
    >= 60 and < 80 => "Repetir examen", // Si nota entre 60 y 79 (corregí el error lógico)
    _ => "Reprobaste examen"            // Cualquier otro caso (_ significa "default")
};

Console.WriteLine(resultado);

// ==================================================================
// BUCLES - WHILE - video(18-19)
// Este programa muestra cómo usar bucles while
// ==================================================================

int numero = 1;
const int valor = 8;
Console.WriteLine("Tabla del : " + valor);  // Muestra qué tabla vamos a calcular

// Bucle WHILE - se ejecuta mientras la condición sea verdadera
while (numero <= 10)
{
    // Imprime la multiplicación: 8 x 1 = 8, 8 x 2 = 16, etc.
    Console.WriteLine(valor + " X " + numero + " = " + valor*numero);
    numero++;  // Incrementa el contador
}

Console.WriteLine("Fin de la tabla");

// ==================================================================
// BUCLES - DO WHILE - video(20)
// Este programa muestra bucles do-while (ejecuta al menos una vez)
// ==================================================================

int numero;
do {
    Console.WriteLine("Introduce cero para salir");
    numero = Convert.ToInt32(Console.ReadLine());  // Lee entrada del usuario
    Console.WriteLine("Numero colocado: " + numero + "\n");
} while(numero != 0);  // Repite mientras el número no sea 0

Console.WriteLine($"Numero valido: {numero}");
Console.WriteLine("fin del programa");

// ==================================================================
// CLASE MATH - video(22)
// Este programa muestra funciones matemáticas útiles
// ==================================================================

int numero = 4;
double numero2 = 50.53;

Console.WriteLine("Potenciacion: " + Math.Pow(numero, 3));      // 4^3 = 64
Console.WriteLine("Raíz cuadrada: " + Math.Sqrt(numero));       // √4 = 2
Console.WriteLine("Valor absoluto: " + Math.Abs(-numero));      // |-4| = 4
Console.WriteLine("redondeo hacia arriba: " + Math.Ceiling(numero2));  // 51
Console.WriteLine("redondeo hacia abajo: " + Math.Floor(numero2));     // 50
Console.WriteLine("redondeo normal " + Math.Round(numero2));           // 51
Console.WriteLine("maximo valor: " + Math.Max(numero, numero2));       // 50.53
Console.WriteLine("minimo valor: " + Math.Min(numero, numero2));       // 4
Console.WriteLine("Valor de PI: " + Math.PI);                          // 3.14159...

// ==================================================================
// CALCULO DEL AREA DE UN CIRCULO - video(22 continuación)
// Aplicación práctica usando Math.PI y Math.Pow
// ==================================================================

Console.WriteLine("Indique el radio del circulo");
double radio = Convert.ToDouble(Console.ReadLine());  // Lee el radio

// Fórmula del área: π × r²
double area = Math.PI * Math.Pow(radio, 2);

Console.WriteLine("Area del circulo: " + Math.Round(area));  // Muestra área redondeada

// ==================================================================
// CLASE STRING - video(23)
// Este programa muestra métodos para trabajar con texto
// ==================================================================

// String literal con @: permite saltos de línea sin usar \n
string linea_texto = @"Esta es la primera linea de texto
    esta es la segunda linea de texto
    esta es la tercera linea";

Console.WriteLine(linea_texto);

// ==================================================================
// MÉTODOS DE LA CLASE STRING - video(23 continuación)
// ==================================================================

string texto = "    HOLA A TODOS    ";
Console.WriteLine("Texto original: " + texto);

// Corrección de los errores en el código original:
Console.WriteLine($"Cantidad de caracteres: {texto.Length}");
Console.WriteLine($"En mayusculas: {texto.ToUpper()}");        // ToUpper (no Tolpper)
Console.WriteLine($"En minusculas: {texto.ToLower()}");        // ToLower (no Tolower)
Console.WriteLine($"Contiene(\"mundo\"): {texto.Contains("mundo")}");
Console.WriteLine($"Inicia con \"HOLA\": {texto.StartsWith("HOLA")}");  // StartsWith (no Startswith)
Console.WriteLine($"Finaliza con \"TODOS\": {texto.EndsWith("TODOS")}");
Console.WriteLine($"Posicion de \"DO\": {texto.IndexOf("DO")}");
Console.WriteLine($"Subtexto(1,4): {texto.Substring(1,4)}");
Console.WriteLine($"Reemplazar \"A TODOS\" por \"MUNDO\": {texto.Replace("A TODOS", "MUNDO")}");
Console.WriteLine($"Longitud después de Trim(): {texto.Trim().Length}");  // Trim quita espacios

// ==================================================================
// ARRAYS - video(24)
// Este programa muestra cómo declarar y usar arrays
// ==================================================================

// Declaración e inicialización de un array de 6 elementos
int[] enteros = new int[6];
enteros[0] = 50;    // Asigna valor al primer elemento (índice 0)
enteros[1] = 30;
enteros[2] = 6;
enteros[3] = 112;
enteros[4] = 20000;
enteros[5] = 60;

Console.WriteLine(enteros[4]);  // Imprime el quinto elemento (índice 4)

// ==================================================================
// ARRAYS CON INICIALIZACIÓN DIRECTA - video(24 continuación)
// ==================================================================

// Forma moderna de inicializar arrays (desde C# 12)
int[] numeros = [20, 4, 18, 933, 650, 80, 2, 4, 96, 78];

// Acceso a elementos individuales por índice
Console.WriteLine(numeros[0]);  // Primer elemento: 20
Console.WriteLine(numeros[1]);  // Segundo elemento: 4
Console.WriteLine(numeros[3]);  // Cuarto elemento: 933
Console.WriteLine(numeros[5]);  // Sexto elemento: 80
Console.WriteLine(numeros[7]);  // Octavo elemento: 4

// ==================================================================
// RECORRER ARRAYS CON FOR - video(24 continuación)
// ==================================================================

int[] numeros = [20, 4, 18, 933, 650, 80, 2, 4, 96, 78];

// Bucle for para recorrer todos los elementos del array
for (int f = 0; f < numeros.Length; f++)  // .Length obtiene el tamaño del array
{
    Console.Write(numeros[f]);  // Imprime el elemento actual
    Console.Write(",");         // Separa con coma
}

// ==================================================================
// PROPIEDAD LENGTH DE ARRAYS - video(24 continuación)
// ==================================================================

int[] numeros = [20, 4, 18, 933, 650, 80, 2, 4, 96, 78];

Console.WriteLine($"Cantidad de elementos: {numeros.Length}");  // Imprime: 10

// ==================================================================
// CLASES - INTRODUCCION - video(26)
// Este programa muestra una clase básica con atributos
// ==================================================================

class Persona
{
    // ATRIBUTOS o CAMPOS de la clase (variables internas)
    string nombre = "homero simpson";
    int edad = 38;
    string direccion = "calle de lo simpson no. 34";
    double salario = 560;
    bool activo = true;

    // MÉTODO PRINCIPAL - punto de entrada del programa
    static void Main()
    {
        // Crear una INSTANCIA (objeto) de la clase Persona
        Persona persona1 = new Persona();
        
        // Acceder a los atributos del objeto e imprimirlos
        Console.WriteLine($"nombre: {persona1.nombre} \n" +
            $"edad: {persona1.edad} \n" +
            $"direccion: {persona1.direccion} \n" +
            $"salario: {persona1.salario} \n" +
            $"activo: {persona1.activo} \n");
            
        Console.ReadKey();  // Espera que el usuario presione una tecla
    }
}

// ==================================================================
// METODOS - INTRODUCCION - video(27)
// Este programa muestra métodos sin parámetros y con/sin retorno
// ==================================================================

class Prueba
{
    // MÉTODO SIN RETORNO (void) y SIN PARÁMETROS
    void saludar()
    {
        Console.WriteLine("hola a todos!");
    }
    
    void despedir()
    {
        Console.WriteLine("Adios a todos!");
    }

    public static void Main()
    {
        // Crear objetos para llamar a los métodos
        Prueba saludo1 = new Prueba();
        Prueba despedida = new Prueba();
        
        // Llamar a los métodos
        saludo1.saludar();
        despedida.despedir();

        Console.ReadKey();
    }
}

// ==================================================================
// METODOS CON RETORNO - video(27 continuación)
// Este programa muestra métodos que devuelven valores
// ==================================================================

class Prueba
{
    void saludar()  // Método sin retorno
    {
        Console.WriteLine("hola a todos!");
    }
    
    // MÉTODO QUE RETORNA UN ENTERO (int)
    public int sumar()
    {
        int valor1 = 23, valor2 = 45, total;
        total = valor1 + valor2;
        return total;  // Devuelve el resultado
    }

    // MÉTODO QUE RETORNA UNA CADENA (string)
    public string despedida()
    {
        string mensaje = "adios a todos";
        return mensaje;  // Devuelve el mensaje
    }

    public static void Main()
    {
        Prueba saludo1 = new Prueba();
        
        saludo1.saludar();  // Llama al método sin retorno
        
        int resultado = saludo1.sumar();  // Llama al método y guarda el resultado
        Console.WriteLine("total de la suma: " + resultado);
        
        Console.WriteLine(saludo1.despedida());  // Imprime el retorno directamente
     
        Console.ReadKey();
    }
}

// ==================================================================
// METODOS CON PARAMETROS - video(28)
// Este programa muestra métodos que reciben datos de entrada
// ==================================================================

class Prueba1
{
    // MÉTODO CON PARÁMETRO - recibe un nombre como entrada
    void saludar(string nombrePersona)
    {
        Console.WriteLine("hola " + nombrePersona);
    }
        
    public static void Main()
    {
        Prueba1 objeto1 = new Prueba1();
        objeto1.saludar("richy");  // Pasa "richy" como argumento

        Console.ReadKey();
    }
}

// ==================================================================
// LOS VIDEOS RESTANTES (29-35) TRATAN TEMAS AVANZADOS:
// ==================================================================

/*
video(29) - METODO CONSTRUCTOR:
  - Método especial que se ejecuta al crear un objeto
  - Inicializa los atributos de la clase
  - Tiene el mismo nombre que la clase
  
video(30) - CAJERO AUTOMATICO:
  - Proyecto práctico que simula un cajero
  - Usa clases, métodos, condicionales y bucles
  
video(31) - THIS:
  - Palabra clave que referencia al objeto actual
  - Se usa para diferenciar variables locales de atributos
  
video(32) - COLABORACION ENTRE CLASES:
  - Cómo diferentes clases trabajan juntas
  - Comunicación entre objetos
  
video(33) - LISTAS:
  - Colecciones dinámicas (pueden cambiar de tamaño)
  - Más flexibles que los arrays
  
video(34) - MAPAS:
  - Colecciones clave-valor (Dictionary en C#)
  - Permiten buscar valores por una clave
  
video(35) - POO, INTRODUCCION:
  - Fundamentos de Programación Orientada a Objetos
  - Encapsulación, herencia y polimorfismo
*/