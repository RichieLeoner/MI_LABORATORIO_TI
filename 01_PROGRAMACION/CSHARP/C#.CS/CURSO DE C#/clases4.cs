using System;

// ======================================
// 1️⃣ CLASE PADRE
// ======================================
class Persona
{
    // ======================================
    // ENCAPSULACIÓN
    // Datos dentro de la clase
    // ======================================
    public string Nombre;
    public int Edad;

    // ======================================
    // MÉTODO VIRTUAL
    // Se puede cambiar en clases hijas
    // ======================================
    public virtual void Mostrar()
    {
        // ======================================
        // ABSTRACCIÓN
        // Solo mostramos lo importante
        // ======================================
        Console.WriteLine(
            "Persona: " + Nombre +
            " - " + Edad
        );
    }
}

// ======================================
// 2️⃣ CLASE HIJA
// HERENCIA
// ======================================
class Estudiante : Persona
{
    // VARIABLE EXTRA
    public string Carrera;

    // ======================================
    // POLIMORFISMO
    // Cambiamos el método Mostrar
    // ======================================
    public override void Mostrar()
    {
        Console.WriteLine(
            "Estudiante: " + Nombre +
            " - " + Edad +
            " - " + Carrera
        );
    }
}

// ======================================
// PROGRAMA PRINCIPAL
// ======================================
class Program
{
    static void Main()
    {
        // ======================================
        // OBJETO PERSONA
        // ======================================
        Persona p = new Persona();

        p.Nombre = "Juan";
        p.Edad = 30;

        p.Mostrar();

        Console.WriteLine();

        // ======================================
        // OBJETO ESTUDIANTE
        // ======================================
        Estudiante e = new Estudiante();

        e.Nombre = "Ana";
        e.Edad = 20;
        e.Carrera = "Software";

        e.Mostrar();
    }
}