using System;
using System.Collections.Generic;

// ==========================================
// 01. SECUENCIA
// ==========================================

// Sintaxis C#:
// instruccion1;
// instruccion2;
// instruccion3;

// Ejemplo ejecutable:
int precio = 100;
int cantidad = 3;
int total = precio * cantidad;
Console.WriteLine(total); // 300


// ==========================================
// 02. IF — CONDICIONAL SIMPLE
// ==========================================

// Sintaxis C#:
// if (condicion) { instrucciones; }

// Ejemplo ejecutable:
int edad = 20;
if (edad >= 18)
{
    Console.WriteLine("Mayor de edad"); // Mayor de edad
}


// ==========================================
// 03. IF / ELSE — CONDICIONAL DOBLE
// ==========================================

// Sintaxis C#:
// if (condicion) { instrucciones1; }
// else { instrucciones2; }

// Ejemplo ejecutable:
int edadUsuario = 16;
if (edadUsuario >= 18)
    Console.WriteLine("Adulto");
else
    Console.WriteLine("Menor de edad"); // Menor de edad


// ==========================================
// 04. IF / ELSE IF / ELSE
// ==========================================

// Sintaxis C#:
// if (condicion1) { instrucciones1; }
// else if (condicion2) { instrucciones2; }
// else { instrucciones3; }

// Ejemplo ejecutable:
int nota = 85;
if (nota >= 90)
    Console.WriteLine("Excelente");
else if (nota >= 70)
    Console.WriteLine("Aprobado"); // Aprobado
else
    Console.WriteLine("Reprobado");


// ==========================================
// 05. SWITCH — SELECCIÓN
// ==========================================

// Sintaxis C#:
// switch (variable) { case valor: instrucciones; break; default: instrucciones; break; }

// Ejemplo ejecutable:
int opcion = 2;
switch (opcion)
{
    case 1: Console.WriteLine("Registrar"); break;
    case 2: Console.WriteLine("Consultar"); break; // Consultar
    default: Console.WriteLine("Opción inválida"); break;
}


// ==========================================
// 06. WHILE — BUCLE CONDICIONAL
// ==========================================

// Sintaxis C#:
// inicializacion; while (condicion) { instrucciones; actualizacion; }

// Ejemplo ejecutable:
int contador = 1;
while (contador <= 3)
{
    Console.WriteLine(contador); // 1, 2, 3
    contador++;
}


// ==========================================
// 07. DO / WHILE — EJECUCIÓN MÍNIMA
// ==========================================

// Sintaxis C#:
// do { instrucciones; actualizacion; } while (condicion);

// Ejemplo ejecutable:
int numero = 1;
do
{
    Console.WriteLine(numero); // 1, 2, 3
    numero++;
}
while (numero <= 3);


// ==========================================
// 08. FOR — BUCLE CONTROLADO
// ==========================================

// Sintaxis C#:
// for (inicializacion; condicion; actualizacion) { instrucciones; }

// Ejemplo ejecutable:
for (int i = 1; i <= 3; i++)
{
    Console.WriteLine(i); // 1, 2, 3
}


// ==========================================
// 09. FOREACH — RECORRER COLECCIÓN
// ==========================================

// Sintaxis C#:
// foreach (tipo elemento in coleccion) { instrucciones; }

// Ejemplo ejecutable:
string[] nombres = { "Ana", "Luis", "Pedro" };
foreach (string nombre in nombres)
{
    Console.WriteLine(nombre); // Ana, Luis, Pedro
}


// ==========================================
// 10. IF ANIDADO
// ==========================================

// Sintaxis C#:
// if (condicion1) { if (condicion2) { instrucciones1; } else { instrucciones2; } } else { instrucciones3; }

// Ejemplo ejecutable:
int edadConductor = 25;
bool tieneLicencia = true;
if (edadConductor >= 18)
{
    if (tieneLicencia)
        Console.WriteLine("Puede conducir"); // Puede conducir
    else
        Console.WriteLine("Necesita licencia");
}
else
    Console.WriteLine("Es menor de edad");


// ==========================================
// 11. BUCLES ANIDADOS
// ==========================================

// Sintaxis C#:
// for (int i = 0; i < limite1; i++) { for (int j = 0; j < limite2; j++) { instrucciones; } }

// Ejemplo ejecutable:
for (int i = 1; i <= 2; i++)
{
    for (int j = 1; j <= 2; j++)
    {
        Console.WriteLine($"{i}-{j}"); // 1-1, 1-2, 2-1, 2-2
    }
}


// ==========================================
// 12. TRY / CATCH — MANEJO DE ERRORES
// ==========================================

// Sintaxis C#:
// try { instrucciones; } catch (Exception error) { manejarError; }

// Ejemplo ejecutable:
try
{
    int resultado = int.Parse("ABC");
}
catch (FormatException)
{
    Console.WriteLine("Dato inválido"); // Dato inválido
}


// ==========================================
// 13. TRY / CATCH / FINALLY
// ==========================================

// Sintaxis C#:
// try { instrucciones; } catch (Exception error) { manejarError; } finally { limpieza; }

// Ejemplo ejecutable:
try
{
    int resultado = 10 / 0;
}
catch (DivideByZeroException)
{
    Console.WriteLine("División inválida"); // División inválida
}
finally
{
    Console.WriteLine("Proceso finalizado"); // Proceso finalizado
}


// ==========================================
// 14. MÉTODO — VOID
// ==========================================

// Sintaxis C#:
// static void Metodo(tipo parametro) { instrucciones; } Metodo(argumento);

// Ejemplo ejecutable:
static void Saludar(string nombre)
{
    Console.WriteLine($"Hola, {nombre}");
}
Saludar("Ana"); // Hola, Ana


// ==========================================
// 15. RETURN — DEVOLVER RESULTADO
// ==========================================

// Sintaxis C#:
// static tipo Metodo(tipo parametro) { instrucciones; return resultado; }

// Ejemplo ejecutable:
static int Sumar(int a, int b)
{
    return a + b;
}
int suma = Sumar(10, 5);
Console.WriteLine(suma); // 15


// ==========================================
// 16. CLASE — OBJETOS
// ==========================================

// Sintaxis C#:
// class NombreClase { public tipo atributo; public void Metodo() { instrucciones; } }

// Ejemplo ejecutable:
Producto producto = new Producto();
producto.Mostrar(); // Teclado


// ==========================================
// 17. CONSTRUCTOR
// ==========================================

// Sintaxis C#:
// class NombreClase { public NombreClase(tipo parametro) { atributo = parametro; } }

// Ejemplo ejecutable:
Producto productoNuevo = new Producto("Laptop");
Console.WriteLine(productoNuevo.Nombre); // Laptop


// ==========================================
// 18. INTERFAZ
// ==========================================

// Sintaxis C#:
// interface INombre { void Metodo(); }
// class NombreClase : INombre { public void Metodo() { instrucciones; } }

// Ejemplo ejecutable:
IAnimal animal = new Perro();
animal.Sonido(); // Guau


// ==========================================
// 19. BREAK — INTERRUMPIR BUCLE
// ==========================================

// Sintaxis C#:
// if (condicionSalida) { break; }

// Ejemplo ejecutable:
for (int i = 1; i <= 5; i++)
{
    if (i == 3) break;
    Console.WriteLine(i); // 1, 2
}


// ==========================================
// 20. CONTINUE — SALTAR ITERACIÓN
// ==========================================

// Sintaxis C#:
// if (condicionSalto) { continue; }

// Ejemplo ejecutable:
for (int i = 1; i <= 5; i++)
{
    if (i == 3) continue;
    Console.WriteLine(i); // 1, 2, 4, 5
}


// ==========================================
// 21. RECURSIÓN
// ==========================================

// Sintaxis C#:
// static tipo Metodo(tipo parametro) { if (condicionBase) return resultadoBase; return Metodo(nuevoParametro); }

// Ejemplo ejecutable:
static int Factorial(int n)
{
    if (n <= 1) return 1;
    return n * Factorial(n - 1);
}
Console.WriteLine(Factorial(5)); // 120


// ==========================================
// 22. ENCAPSULAMIENTO
// ==========================================

// Sintaxis C#:
// private tipo atributo; public tipo Obtener() { return atributo; } public void Establecer(tipo valor) { atributo = valor; }

// Ejemplo ejecutable:
Cuenta cuenta = new Cuenta();
cuenta.Depositar(500);
Console.WriteLine(cuenta.Obtener()); // 500


// ==========================================
// 23. ABSTRACCIÓN
// ==========================================

// Sintaxis C#:
// abstract class NombreClase { public abstract void Ejecutar(); }

// Ejemplo ejecutable:
Vehiculo vehiculo = new Auto();
vehiculo.Mover(); // Auto en movimiento


// ==========================================
// 24. HERENCIA
// ==========================================

// Sintaxis C#:
// class ClaseHija : ClasePadre { instrucciones; }

// Ejemplo ejecutable:
Perro perro = new Perro();
perro.Comer(); // Está comiendo


// ==========================================
// 25. POLIMORFISMO
// ==========================================

// Sintaxis C#:
// public virtual void Ejecutar() { instrucciones; }
// public override void Ejecutar() { instrucciones; }

// Ejemplo ejecutable:
Animal animalPolimorfico = new Perro();
animalPolimorfico.Sonido(); // Guau


// ==========================================
// 26. SOBRECARGA DE MÉTODOS
// ==========================================

// Sintaxis C#:
// Metodo(tipo valor1); Metodo(tipo valor1, tipo valor2);

// Ejemplo ejecutable:
Calculadora calculadora = new Calculadora();
Console.WriteLine(calculadora.Sumar(5)); // 5
Console.WriteLine(calculadora.Sumar(5, 3)); // 8


// ==========================================
// 27. COMPOSICIÓN
// ==========================================

// Sintaxis C#:
// class ClasePrincipal { private ClaseComponente componente = new ClaseComponente(); }

// Ejemplo ejecutable:
Auto auto = new Auto();
auto.Encender(); // Motor encendido


// ==========================================
// 28. ARRAY — ARREGLO
// ==========================================

// Sintaxis C#:
// tipo[] nombre = { valor1, valor2, valor3 };

// Ejemplo ejecutable:
int[] precios = { 100, 200, 300 };
Console.WriteLine(precios[1]); // 200


// ==========================================
// 29. LIST — LISTA DINÁMICA
// ==========================================

// Sintaxis C#:
// List<tipo> nombre = new List<tipo>(); nombre.Add(valor); nombre.Remove(valor); nombre[index];

// Ejemplo ejecutable:
List<string> lista = new List<string>();
lista.Add("Ana");
lista.Add("Luis");
lista.Remove("Ana");
Console.WriteLine(lista[0]); // Luis


// ==========================================
// 30. TUPLE — TUPLA
// ==========================================

// Sintaxis C#:
// (tipo1, tipo2, tipo3) nombre = (valor1, valor2, valor3);

// Ejemplo ejecutable:
(string, int, double) persona = ("Ana", 25, 60.5);
var (nombrePersona, edadPersona, peso) = persona;
Console.WriteLine($"{nombrePersona}, {edadPersona}, {peso}"); // Ana, 25, 60.5


// ==========================================
// 31. DICTIONARY — DICCIONARIO
// ==========================================

// Sintaxis C#:
// Dictionary<tipoClave, tipoValor> nombre = new Dictionary<tipoClave, tipoValor>(); nombre.Add(clave, valor);

// Ejemplo ejecutable:
Dictionary<int, string> usuarios = new Dictionary<int, string>();
usuarios.Add(1, "Carlos");
usuarios.Add(2, "Ana");
Console.WriteLine(usuarios[1]); // Carlos


// ==========================================
// 32. HASHSET — CONJUNTO ÚNICO
// ==========================================

// Sintaxis C#:
// HashSet<tipo> nombre = new HashSet<tipo>(); nombre.Add(valor); nombre.Remove(valor); nombre.Contains(valor);

// Ejemplo ejecutable:
HashSet<int> numeros = new HashSet<int>();
numeros.Add(10);
numeros.Add(20);
numeros.Add(10);
Console.WriteLine(numeros.Count); // 2
Console.WriteLine(numeros.Contains(20)); // True


// ==========================================
// CLASES DE APOYO PARA LOS EJEMPLOS
// ==========================================

class Producto
{
    public string Nombre;
    public Producto() { Nombre = "Teclado"; }
    public Producto(string nombre) { Nombre = nombre; }
    public void Mostrar() => Console.WriteLine(Nombre);
}

interface IAnimal
{
    void Sonido();
}

class Animal
{
    public virtual void Sonido() => Console.WriteLine("Sonido animal");
    public void Comer() => Console.WriteLine("Está comiendo");
}

class Perro : Animal, IAnimal
{
    public override void Sonido() => Console.WriteLine("Guau");
}

class Cuenta
{
    private decimal saldo;
    public decimal Obtener() => saldo;
    public void Depositar(decimal valor) { if (valor > 0) saldo += valor; }
}

abstract class Vehiculo
{
    public abstract void Mover();
}

class Auto : Vehiculo
{
    private Motor motor = new Motor();
    public override void Mover() => Console.WriteLine("Auto en movimiento");
    public void Encender() => motor.Encender();
}

class Motor
{
    public void Encender() => Console.WriteLine("Motor encendido");
}

class Calculadora
{
    public int Sumar(int a) => a;
    public int Sumar(int a, int b) => a + b;
}