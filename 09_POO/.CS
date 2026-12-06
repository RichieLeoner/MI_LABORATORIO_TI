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
