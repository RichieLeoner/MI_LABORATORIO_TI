using System;

// ===============================
// CLASE PADRE
// ===============================
class Persona
{
    // VARIABLES
    public string Nombre;
    public int Edad;

    // MÉTODO
    public void MostrarPersona()
    {
        Console.WriteLine("Nombre: " + Nombre);
        Console.WriteLine("Edad: " + Edad);
    }
}

// ===============================
// CLASE HIJA
// HEREDA DE PERSONA
// ===============================
class Estudiante : Persona
{
    // VARIABLE EXTRA
    public string Carrera;

    // MÉTODO EXTRA
    public void MostrarEstudiante()
    {
        Console.WriteLine("Carrera: " + Carrera);
    }
}

// ===============================
// PROGRAMA PRINCIPAL
// ===============================
class Program
{
    static void Main()
    {
        // CREAR OBJETO
        Estudiante e = new Estudiante();

        // VARIABLES HEREDADAS
        e.Nombre = "Ana";
        e.Edad = 20;

        // VARIABLE PROPIA
        e.Carrera = "Software";

        // MÉTODOS HEREDADOS
        e.MostrarPersona();

        // MÉTODO PROPIO
        e.MostrarEstudiante();
    }
}