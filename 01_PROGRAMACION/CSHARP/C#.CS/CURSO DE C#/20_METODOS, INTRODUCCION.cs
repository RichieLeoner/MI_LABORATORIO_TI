// parte_1 vidio 27

class Prueba
{
    void saludar() // metode que no retorna datos
    {
        Console.WriteLine("hola atodos!");
    }
 
    public int sumar()
    {
        int valor1 = 23, valor2 = 45, total;
        total = valor1 + valor2;
        return total;
    }

    public string despedida()
    {
        string mensaje = "Adios atodos!";
        return mensaje;
    }
    public static void Main()
    { 
        Prueba saluda1 = new Prueba();
        Prueba despedir1 = new Prueba();
        saluda1.saludar();
        int resultado = saluda1.sumar();
        Console.WriteLine("total de la suma es: " + resultado);
        Console.WriteLine(despedir1.despedida());
       



        Console.ReadKey();

    }
    
}