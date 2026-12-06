// METODOS CON PARAMETROS video(28)
 
using System;

class Prueba
{
    string nombre = "Homero Simpson";

    void saludar()
    {
        Console.WriteLine("Hola " + nombre);
    }

    void saludo()
    {
        Console.WriteLine("Hola2 " + nombre);
    }

    public static void Main()
    {
        Prueba objeto1 = new Prueba();

        objeto1.saludar();
        objeto1.saludo();

        Console.ReadKey();  
    }
}
