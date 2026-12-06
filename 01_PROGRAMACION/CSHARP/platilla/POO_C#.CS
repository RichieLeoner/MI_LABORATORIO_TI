using System;
using System.Collections.Generic;

// ======================================================
// NIVEL 1. POO BÁSICA
// ======================================================

// 01. CLASE — Plantilla de objetos
// Sintaxis: class NombreClase { atributos; metodos; }

class Producto
{
    public string Nombre = "Laptop";
    public void Mostrar() => Console.WriteLine(Nombre);
}

// Ejemplo:
Producto producto = new Producto();
producto.Mostrar(); // Laptop


// 02. OBJETO — Instancia de una clase
// Sintaxis: NombreClase objeto = new NombreClase();

Producto producto2 = new Producto();
Console.WriteLine(producto2.Nombre); // Laptop


// 03. ATRIBUTOS — Datos de una clase
// Sintaxis: public tipo nombre;

class Persona
{
    public string Nombre = "Carlos";
    public int Edad = 30;
}

// Ejemplo:
Persona persona = new Persona();
Console.WriteLine(persona.Nombre); // Carlos


// 04. MÉTODOS — Comportamientos de una clase
// Sintaxis: public void Metodo() { instrucciones; }

class Calculadora
{
    public void Sumar()
    {
        Console.WriteLine(10 + 5);
    }
}

// Ejemplo:
Calculadora calculadora = new Calculadora();
calculadora.Sumar(); // 15


// 05. CONSTRUCTOR — Inicializar objetos
// Sintaxis: public NombreClase(tipo parametro) { atributo = parametro; }

class Usuario
{
    public string Nombre;

    public Usuario(string nombre)
    {
        Nombre = nombre;
    }
}

// Ejemplo:
Usuario usuario = new Usuario("Ana");
Console.WriteLine(usuario.Nombre); // Ana


// 06. PROPIEDADES — Controlar acceso a datos
// Sintaxis: public tipo Nombre { get; set; }

class Cliente
{
    public string Nombre { get; set; } = "Pedro";
}

// Ejemplo:
Cliente cliente = new Cliente();
Console.WriteLine(cliente.Nombre); // Pedro


// 07. THIS — Referencia al objeto actual
// Sintaxis: this.atributo = parametro;

class Empleado
{
    public string Nombre;

    public Empleado(string nombre)
    {
        this.Nombre = nombre;
    }
}

// Ejemplo:
Empleado empleado = new Empleado("Luis");
Console.WriteLine(empleado.Nombre); // Luis


// 08. STATIC — Miembro perteneciente a la clase
// Sintaxis: public static tipo Nombre;

class Configuracion
{
    public static string Empresa = "TechSystem";
}

// Ejemplo:
Console.WriteLine(Configuracion.Empresa); // TechSystem


// 09. SOBRECARGA DE CONSTRUCTORES
// Sintaxis: public NombreClase() {} public NombreClase(tipo valor) {}

class Articulo
{
    public string Nombre;

    public Articulo()
    {
        Nombre = "Sin nombre";
    }

    public Articulo(string nombre)
    {
        Nombre = nombre;
    }
}

// Ejemplo:
Articulo articulo1 = new Articulo();
Articulo articulo2 = new Articulo("Mouse");
Console.WriteLine(articulo1.Nombre); // Sin nombre
Console.WriteLine(articulo2.Nombre); // Mouse


// 10. SOBRECARGA DE MÉTODOS
// Sintaxis: Metodo(tipo a); Metodo(tipo a, tipo b);

class Operaciones
{
    public int Sumar(int a) => a;
    public int Sumar(int a, int b) => a + b;
}

// Ejemplo:
Operaciones operaciones = new Operaciones();
Console.WriteLine(operaciones.Sumar(5)); // 5
Console.WriteLine(operaciones.Sumar(5, 3)); // 8


// ======================================================
// NIVEL 2. POO INTERMEDIA
// ======================================================

// 11. HERENCIA — Reutilizar otra clase
// Sintaxis: class ClaseHija : ClasePadre { }

class Animal
{
    public void Comer() => Console.WriteLine("Está comiendo");
}

class Gato : Animal { }

// Ejemplo:
Gato gato = new Gato();
gato.Comer(); // Está comiendo


// 12. COMPOSICIÓN — Una clase contiene otra
// Sintaxis: private ClaseComponente componente = new ClaseComponente();

class Motor
{
    public void Encender() => Console.WriteLine("Motor encendido");
}

class Automovil
{
    private Motor motor = new Motor();

    public void Arrancar() => motor.Encender();
}

// Ejemplo:
Automovil automovil = new Automovil();
automovil.Arrancar(); // Motor encendido


// 13. AGREGACIÓN — Una clase recibe otra independiente
// Sintaxis: class Principal { private Componente componente; }

class Departamento
{
    public string Nombre = "Informática";
}

class Universidad
{
    public Departamento Departamento;

    public Universidad(Departamento departamento)
    {
        Departamento = departamento;
    }
}

// Ejemplo:
Departamento departamento = new Departamento();
Universidad universidad = new Universidad(departamento);
Console.WriteLine(universidad.Departamento.Nombre); // Informática


// 14. ENUM — Conjunto de constantes
// Sintaxis: enum Nombre { Valor1, Valor2, Valor3 }

enum EstadoPedido
{
    Pendiente,
    Procesando,
    Finalizado
}

// Ejemplo:
EstadoPedido estado = EstadoPedido.Finalizado;
Console.WriteLine(estado); // Finalizado


// 15. STRUCT — Tipo de valor personalizado
// Sintaxis: struct Nombre { public tipo Atributo; }

struct Coordenada
{
    public int X;
    public int Y;
}

// Ejemplo:
Coordenada punto = new Coordenada { X = 10, Y = 20 };
Console.WriteLine($"{punto.X}, {punto.Y}"); // 10, 20


// 16. RECORD — Datos inmutables por defecto
// Sintaxis: record Nombre(tipo Propiedad);

record PersonaRecord(string Nombre, int Edad);

// Ejemplo:
PersonaRecord personaRecord = new("Ana", 25);
Console.WriteLine(personaRecord.Nombre); // Ana


// 17. NAMESPACE — Organizar clases
// Sintaxis: namespace NombreEspacio { class NombreClase { } }

// Ejemplo:
namespace Aplicacion
{
    class Servicio
    {
        public static void Ejecutar() =>
            Console.WriteLine("Servicio ejecutado");
    }
}

Aplicacion.Servicio.Ejecutar(); // Servicio ejecutado


// ======================================================
// NIVEL 3. LOS CUATRO PILARES DE LA POO
// ======================================================

// 18. ENCAPSULAMIENTO — Proteger los datos
// Sintaxis: private tipo atributo; public tipo Propiedad { get; set; }

class CuentaBancaria
{
    private decimal saldo;

    public decimal Saldo => saldo;

    public void Depositar(decimal cantidad)
    {
        if (cantidad > 0)
            saldo += cantidad;
    }
}

// Ejemplo:
CuentaBancaria cuenta = new CuentaBancaria();
cuenta.Depositar(500);
Console.WriteLine(cuenta.Saldo); // 500


// 19. ABSTRACCIÓN — Ocultar detalles de implementación
// Sintaxis: abstract class Nombre { public abstract void Metodo(); }

abstract class Figura
{
    public abstract double CalcularArea();
}

class Cuadrado : Figura
{
    public double Lado = 5;

    public override double CalcularArea() => Lado * Lado;
}

// Ejemplo:
Figura figura = new Cuadrado();
Console.WriteLine(figura.CalcularArea()); // 25


// 20. HERENCIA — Extender una clase existente
// Sintaxis: class Hija : Padre { }

class Vehiculo
{
    public void Arrancar() => Console.WriteLine("Vehículo arrancado");
}

class Motocicleta : Vehiculo { }

// Ejemplo:
Motocicleta motocicleta = new Motocicleta();
motocicleta.Arrancar(); // Vehículo arrancado


// 21. POLIMORFISMO — Diferentes comportamientos
// Sintaxis: virtual en padre; override en hija.

class AnimalPolimorfico
{
    public virtual void HacerSonido() =>
        Console.WriteLine("Sonido animal");
}

class Perro : AnimalPolimorfico
{
    public override void HacerSonido() =>
        Console.WriteLine("Guau");
}

// Ejemplo:
AnimalPolimorfico animal = new Perro();
animal.HacerSonido(); // Guau


// ======================================================
// NIVEL 4. POO AVANZADA
// ======================================================

// 22. INTERFAZ — Contrato de implementación
// Sintaxis: interface INombre { void Metodo(); }

interface IPago
{
    void Procesar();
}

class PagoTarjeta : IPago
{
    public void Procesar() =>
        Console.WriteLine("Pago con tarjeta");
}

// Ejemplo:
IPago pago = new PagoTarjeta();
pago.Procesar(); // Pago con tarjeta


// 23. CLASE SELLADA — Impedir herencia
// Sintaxis: sealed class NombreClase { }

sealed class Seguridad
{
    public void Validar() =>
        Console.WriteLine("Acceso validado");
}

// Ejemplo:
Seguridad seguridad = new Seguridad();
seguridad.Validar(); // Acceso validado


// 24. MÉTODO ABSTRACTO
// Sintaxis: public abstract tipo Metodo();

abstract class EmpleadoBase
{
    public abstract decimal CalcularSalario();
}

class EmpleadoFijo : EmpleadoBase
{
    public override decimal CalcularSalario() => 30000;
}

// Ejemplo:
EmpleadoBase trabajador = new EmpleadoFijo();
Console.WriteLine(trabajador.CalcularSalario()); // 30000


// 25. MÉTODO VIRTUAL
// Sintaxis: public virtual void Metodo() { }

class Base
{
    public virtual void Mostrar() =>
        Console.WriteLine("Clase base");
}

class Derivada : Base
{
    public override void Mostrar() =>
        Console.WriteLine("Clase derivada");
}

// Ejemplo:
Base objeto = new Derivada();
objeto.Mostrar(); // Clase derivada


// 26. CLASE GENÉRICA — Reutilizar tipos
// Sintaxis: class Nombre<T> { public T Dato; }

class Caja<T>
{
    public T Dato { get; set; }
}

// Ejemplo:
Caja<int> caja = new Caja<int>();
caja.Dato = 100;
Console.WriteLine(caja.Dato); // 100


// 27. MÉTODO GENÉRICO
// Sintaxis: static T Metodo<T>(T valor) { return valor; }

static T Obtener<T>(T valor)
{
    return valor;
}

// Ejemplo:
Console.WriteLine(Obtener<int>(50)); // 50
Console.WriteLine(Obtener<string>("Hola")); // Hola


// 28. DELEGATE — Referencia a métodos
// Sintaxis: delegate tipo Nombre(tipo parametro);

delegate int Operacion(int a, int b);

// Ejemplo:
Operacion multiplicar = (a, b) => a * b;
Console.WriteLine(multiplicar(5, 3)); // 15


// 29. EVENT — Notificar cambios
// Sintaxis: public event Action NombreEvento;

class Alarma
{
    public event Action? Activada;

    public void Encender()
    {
        Activada?.Invoke();
    }
}

// Ejemplo:
Alarma alarma = new Alarma();
alarma.Activada += () => Console.WriteLine("Alarma activada");
alarma.Encender(); // Alarma activada


// 30. INDEXER — Acceder a objetos mediante índices
// Sintaxis: public tipo this[int index] { get; set; }

class Coleccion
{
    private int[] datos = { 10, 20, 30 };

    public int this[int index]
    {
        get => datos[index];
        set => datos[index] = value;
    }
}

// Ejemplo:
Coleccion coleccion = new Coleccion();
Console.WriteLine(coleccion[1]); // 20


// 31. EXTENSION METHOD — Ampliar tipos existentes
// Sintaxis: static tipo Metodo(this Tipo objeto) { }

static class Extensiones
{
    public static int Duplicar(this int numero) =>
        numero * 2;
}

// Ejemplo:
Console.WriteLine(5.Duplicar()); // 10


// 32. DEPENDENCY INJECTION — Inyectar dependencias
// Sintaxis: public Clase(IInterfaz dependencia) { }

interface INotificacion
{
    void Enviar();
}

class Correo : INotificacion
{
    public void Enviar() =>
        Console.WriteLine("Correo enviado");
}

class ServicioNotificacion
{
    private readonly INotificacion notificacion;

    public ServicioNotificacion(INotificacion notificacion)
    {
        this.notificacion = notificacion;
    }

    public void Ejecutar() => notificacion.Enviar();
}

// Ejemplo:
INotificacion correo = new Correo();
ServicioNotificacion servicio = new ServicioNotificacion(correo);
servicio.Ejecutar(); // Correo enviado


// 33. INYECCIÓN POR PROPIEDAD
// Sintaxis: public IInterfaz Propiedad { get; set; }

class ServicioPropiedad
{
    public INotificacion Notificacion { get; set; }

    public void Ejecutar() => Notificacion.Enviar();
}

// Ejemplo:
ServicioPropiedad servicioPropiedad = new ServicioPropiedad
{
    Notificacion = new Correo()
};
servicioPropiedad.Ejecutar(); // Correo enviado


// 34. INYECCIÓN POR MÉTODO
// Sintaxis: void Metodo(IInterfaz dependencia) { }

class ServicioMetodo
{
    public void Ejecutar(INotificacion notificacion)
    {
        notificacion.Enviar();
    }
}

// Ejemplo:
ServicioMetodo servicioMetodo = new ServicioMetodo();
servicioMetodo.Ejecutar(new Correo()); // Correo enviado


// 35. EXPRESIÓN LAMBDA — Función anónima
// Sintaxis: (parametros) => expresion;

Func<int, int, int> sumar = (a, b) => a + b;

// Ejemplo:
Console.WriteLine(sumar(10, 5)); // 15


// 36. LINQ — Consultar colecciones
// Sintaxis: coleccion.Where(condicion).Select(transformacion);

List<int> numeros = new List<int> { 1, 2, 3, 4, 5 };

var pares = numeros.Where(n => n % 2 == 0);

// Ejemplo:
foreach (int par in pares)
    Console.WriteLine(par); // 2, 4


// 37. NULLABLE — Permitir valores nulos
// Sintaxis: tipo? variable = null;

int? numeroOpcional = null;

// Ejemplo:
numeroOpcional = 25;
Console.WriteLine(numeroOpcional ?? 0); // 25


// 38. RECORD WITH — Crear copia modificada
// Sintaxis: var copia = objeto with { Propiedad = valor };

PersonaRecord original = new("Luis", 30);

// Ejemplo:
PersonaRecord copia = original with { Edad = 35 };
Console.WriteLine(copia.Edad); // 35


// 39. PATRÓN DE DISPOSICIÓN — Liberar recursos
// Sintaxis: using (var objeto = new Recurso()) { }

using (var memoria = new System.IO.MemoryStream())
{
    Console.WriteLine("Recurso disponible"); // Recurso disponible
}


// 40. PATRÓN SINGLETON — Instancia única
// Sintaxis: private static readonly Clase instancia = new Clase();

class Singleton
{
    private static readonly Singleton instancia = new Singleton();

    private Singleton() { }

    public static Singleton Instancia => instancia;
}

// Ejemplo:
Singleton instancia1 = Singleton.Instancia;
Singleton instancia2 = Singleton.Instancia;
Console.WriteLine(ReferenceEquals(instancia1, instancia2)); // True