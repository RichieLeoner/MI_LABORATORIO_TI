// 19_CLASES, INTRODUCCION

//definición de la clase Persona
//2 references

class Persona
{
    string nombre = "Homero Simpson";
    int edad = 38;
    string direccion = "Calle siempre viva no. 742";
    double salario = 560;
    bool activo = true;

    //0 references
static void Main() // método principal de la clase
{
    //instanciar la clase persona
    Persona persona1 = new Persona();
    Console.WriteLine($"Nombre: {persona1.nombre} \n" +
    $"Edad: {persona1.edad}\n" +
    $"Direccion: {persona1.direccion}\n" +
    $"Salario: {persona1.salario}\n" +
    $"Activo: {persona1.activo}");
}

Console.ReadKey();
}