// CONCATENACION DE VALORES video(6)

string minombre = "informationfig";
int edad = 20;
bool Activo = false;
DateTime fecha = DateTime.Now;
float precio = 1.500f;
decimal descuento = 10.50m;
double descuento_2 = 10.50;

Console.WriteLine(minombre);
Console.WriteLine(edad);
edad = 50;
Console.WriteLine(edad);
Console.WriteLine(fecha);
Console.WriteLine(descuento);
Console.WriteLine(precio);
Console.WriteLine(descuento_2);

//  CONSTANTES video(8)
var numero = 10.20;
Console.WriteLine(numero);
numero = 3000;
Console.WriteLine(numero);

const int numero2 = 150;
Console.WriteLine("valor de constante: " + numero2);

// CASTING video(9)

// casting implicito

int valor = 200;
double total = valor;
Concole.Wroteline("implicito: "+total);

// casting explicito

double precio = 500.23;
int descuento = (int)precio;
Concole.Wroteline("explicito: "+descuento);

char letra = 'A';
int codigoAsci = letras;
Console.WriteLine(codigoAsci);

string palabra = "123456";
int numero = Concole.ToInt32(palabra);
Concole.Whiteline(numero);

// OPERADORES ARITMETICOS video(10)
int valor1 = 90, valor2 = 70, valor3 = 10;

//operador de suma
int total = valor1 + valor2;
Console.WriteLine("Total de la suma: " + total);
Console.WriteLine(valor1 + valor2);

//resta
int direfencia = valor1 - valor2;
Console.WriteLine("Total de la resta: " + direfencia);


// OPERADORES DE INCREMENTO Y DECREMENTO video(12)

// ###########################################

// | OPERADORES DE COMPARACION video(13)
int a=1, b=1;
string resultado;

//operador mayor que
resultado = (a > b)? "Sí" : "No";
Console.WriteLine(resultado);

//operador menor que
resultado = (a < b) ? "Sí" : "No";
Console.WriteLine(resultado);

//operador igual a
resultado = (a == b) ? "Sí" : "No";
Console.WriteLine(resultado);

//operador mayor o igual a
resultado = (a >= b) ? "Sí" : "No";

// OPERADORES LOGICOS -AND, OR, NOT video(14)
 int numero1 = 433, numero2 = 90, numero3 = 50;
bool resultado;

//operator AND (y)
resultado = numero1 < numero2 && numero1 < numero3;
Console.WriteLine(resultado);

//operator OR (o)
resultado = numero1 < numero2 || numero1 < numero3;
Console.WriteLine(resultado);

//operator NOT (No)
resultado = numero1 < numero2 || numero1 < numero3;
Console.WriteLine(!resultado);

// ############################################
int numero1 = 433, numero2 = 90, numero3 = 50;
bool resultado;

//operator AND (y)
resultado = numero1 < numero2 && numero1 < numero3;
Console.WriteLine(resultado);

//operator OR (o)
resultado = numero1 < numero2 || numero1 < numero3;
Console.WriteLine(resultado);

//operator NOT (No)
resultado = numero1 < numero2 || numero1 < numero3;
Console.WriteLine(!resultado);

// CONDICIONALES - IF, ELSE video(15)
Console.WriteLine("Nota final del alumno");
int nota = 40;

if (nota > 70)
{
    Console.WriteLine("Felicidades pasaste el examen con:" + nota);
}
else if (nota < 70 && nota > 50)
{
    Console.WriteLine("Debes repetir examen, sacaste: " + nota);
}
else
{
    Console.WriteLine("Has reprobado el examen, sacaste: " +nota);
}

// CONDICIONALES - SWITCH, CASE video(16)

// #################################################

// CONDICIONALES - SWITCH, EXPRESIONES video(17)
int nota = 64;
string resultado = nota switch
{
    >= 80 => "Passste el examen",
    >= 69 and > 60 => "Repetir examen",
    _ => "Reprobaste examen"
};

Console.WriteLine(resultado);


// ####################################
int numero = 1;
const int valor = 8;
Console.WriteLine("Tabla del : " + numero);
while (numero <= 10)
{
    Console.WriteLine(valor + " X " + numero+ " = "+ valor*numero);
    numero++;
}

Console.WriteLine("Fin de la tabla");

// ###########################################
int numero;
do {
    Console.WriteLine("Introduce cero para salir");
    numero = Convert.ToInt32(Console.ReadLine());
    Console.WriteLine("Numero colocado: " + numero+"\n");

}while(numero != 0);
Console.WriteLine($"Numero valido: {numero}");
Console.WriteLine("fin del programa");

// ##########################################
// CLASE MATH video(22)
//potenciación
int numero = 4;
double numero2 = 50.53;
Console.WriteLine("Potenciacion: " + Math.Pow(numero, 3));
Console.WriteLine("Raíz cuadrada: " + Math.Sqrt(numero));
Console.WriteLine("Valor absoluto: " + Math.Abs(numero));
Console.WriteLine("redondeo hacia arriba: " + Math.Ceiling(numero2));
Console.WriteLine("redondeo hacia abajo: " + Math.Floor(numero2));
Console.WriteLine("redondeo normal " + Math.Round(numero2));
Console.WriteLine("maximo valor: " + Math.Max(numero, numero2));
Console.WriteLine("minimo valor: " + Math.Min(numero, numero2));
Console.WriteLine("Valor de PI: " + Math.PI);

// ######################################
Console.WriteLine("Indique el radio del circulo");
double radio = Convert.ToDouble(Console.ReadLine());

double area = Math.PI * Math.Pow(radio, 2);

Console.WriteLine("Area del circulo: " + Math.Round(area));

// ############################################
//  CLASE STRING video(23)
string linea_texto = @"Esta es la primera linea de texto
    esta es la segunda linea de texto
    esta es la tercera linea";

Console.WriteLine(linea_texto);

// #################################
string texto = "    HOLA A TODOS    ";
Console.WriteLine("Texto: " + texto);

Console.WriteLine($"Cantidad de caracteres: {texto.Length}");
Console.WriteLine($"En mayusculas: {texto.Tolpper()}");  // Error: debería ser ToUpper()
Console.WriteLine($"En minusculas: {texto.Tolower()}");  // Error: debería ser ToLower()
Console.WriteLine($"Contiene(\"mundo\"): {texto.Contains("mundo")}");
Console.WriteLine($"Inicia con: {texto.Startswith(\"HOLA")}");  // Error: debería ser StartsWith()
Console.WriteLine($"Finaliza con: {texto.EndsWith("TODOS")}");
Console.WriteLine($"Posicion de: (\"LA\"): {texto.IndexOf("DO")}");
Console.WriteLine($"Subtexto(1,4): {texto.Substring(1,4)}");
Console.WriteLine($"Reemplazar(\"A TODOS\", \"MUNDO\"): {texto.Replace("A TODOS", "MUNDO")}");
Console.WriteLine($"Contar espacios: {texto.Trim().Length}");

// ##################################
// ARRAYS video(24)
int[] enteros = new int[6];
enteros[0] = 50;
enteros[1] = 30;
enteros[2] = 6;
enteros[3] = 112;
enteros[4] = 20000;
enteros[5] = 60;

Console.WriteLine(enteros[4]);

// ######################################
int[] numeros = [20, 4, 18, 933, 650, 80, 2, 4, 96, 78];

Console.WriteLine(numeros[0]);
Console.WriteLine(numeros[1]);
Console.WriteLine(numeros[3]);
Console.WriteLine(numeros[5]);
Console.WriteLine(numeros[7]);

// ##################################
int[] numeros = [20, 4, 18, 933, 650, 80, 2, 4, 96, 78];

for (int f = 0; f < numeros.Length; f++)
{
    Console.Write(numeros[f]);
    Console.Write(",");
}

// #################################
int[] numeros = [20, 4, 18, 933, 650, 80, 2, 4, 96, 78];

Console.WriteLine($"Cantidad de elementos: {numeros.Length}");


//ARRAYS - OPERACIONES video(25)

double numero = 50.53;
double numero2 = 30.53;
Console.WriteLine("poteciacion: "+Math.Pow(numero, 3));
Console.WriteLine("raiz cuadroda: "+Math.Sqrt(numero));
Console.WriteLine("valor adsoludo: "+Math.Abs(numero));
Console.WriteLine("reducion hacia arriba: "+Math.Ceiling(numero));
Console.WriteLine("reducion hacia abajo: "+Math.Floor(numero));
Console.WriteLine("reducion nomal: "+Math.Round(numero));
Console.WriteLine("maximo valor: "+Math.Max(numero, numero2));
Console.WriteLine("minimo valor: "+Math.Min(numero, numero2));
Console.WriteLine("valor de pi: "+Math.PI);


Console.WriteLine("el radio del un circulo");
double radio = Convert.ToDouble(Console.ReadLine());

double area = Math.PI*Math.Pow(radio, 2);

Console.ReadKey();

//CLASES, INTRODUCCION video(26) 

//clases

class Persona
{
    string nombre = "homero simpson";
    int edad = 38;
    string direccion = "calle de lo simpson no. 34";
    double salario = 560;
    bool activo =true;

    static void Main() //metodo principal de la clase
    {

        //intacia de la clase persona
        Persona persona1 = new Persona();
        Console.WriteLine($"nombre: {persona1.nombre} \n"+
            $"edad: {persona1.edad} \n"+
            $"direccion: {persona1.edad} \n"+
            $"salario: {persona1.salario} \n"+
            $"direccion: {persona1.direccion} \n"+
            $"activo: {persona1.activo} \n");
            
        Console.ReadKey();
    }

}

// METODOS, INTRODUCCION video(27)

class Prueba
{
    void saludar()//metodo que no retorno datos
    {
        Console.WriteLine("hola a todos!");
    }
    void despedir()//metodo que no retorno datos
    {
        Console.WriteLine("Adios a todos!");
    }

    public static void Main()
    {
        Prueba saludo1 = new Prueba();
        Prueba despedida = new Prueba();
        saludo1.saludar();
        despedida.despedir();


        Console.ReadKey();
    }

    
}

// ############################################

class Prueba
{
    void saludar()//metodo que no retorno datos
    {
        Console.WriteLine("hola a todos!");
    }
    public int sumar()
    {
        int valor1 = 23, valor2 = 45, total;
        total = valor1 + valor2;
        return valor1 + valor2;
    }

    public string despedida()
    {
        string mensaje = "adios a todos";
        return mensaje;
    }

    public static void Main()
    {
        Prueba saludo1 = new Prueba();
        Prueba despedida = new Prueba();
        saludo1.saludar();
        int resultado = saludo1.sumar();
        Console.WriteLine("total de la sumas:" + resultado);
        Console.WriteLine(despedida.despedida());
     
       Console.ReadKey();
    }
    
}

// METODOS CON PARAMETROS video(28)
class Prueba1
{
    void saludar()
    {

        Console.WriteLine("hola richy");

    }
        
    public static void Main()
    {
        Prueba1 objeto1 = new Prueba1();
        objeto1.saludar();

        
        Console.ReadKey();
    }
       
}
/////////////////////////////////////////////////////
class Prueba
{
    string nombre = "richy rosario";
    void Saludar()
    {
        Console.WriteLine("hola " + nombre);
    }
    void Saluda()
    {
        Console.WriteLine("saludor "+ nombre);
    }

       public static void Main()
    {
       Prueba objeto= new Prueba();
        objeto.Saludar();
        objeto.Saluda();

        Console.ReadKey();
    }

}

/////////////////////////////////////

class Prueba
{
 
    void Saludar(string nombre, int edad) 
    {
        Console.WriteLine($"Nombre: {nombre} \nEdad: {edad}");

    }
   
   int sumA(int a, int b)
    {
        return (a + b); //video(28) minuto: 10:00
    }
    public static void Main()
    {
      Prueba objeto1 = new Prueba();
        Console.WriteLine("escri tu nomdre");
        string nombre = Console.ReadLine();

        Console.WriteLine("escri tu edad");
        int edad = Convert.ToInt32(Console.ReadLine());

        objeto1.Saludar(nombre, edad);
        int resultado = objeto1.sumA(2, 6);
        Console.WriteLine(resultado);


        Console.ReadKey();
    }

}


//  METODO CONSTRUCTOR video(29)
// CAJERO AUTOMATICO video(30)
// THIS video(31)
// COLABORACION ENTRE CLASES video(32)
//  LISTAS video(33)
//  MAPAS video(34)
// POO, INTRODUCCION video (35)


class Prueba
{
    string nombre = "richy rosario";

    void saludar() 
    {
        Console.WriteLine("hola " + nombre);

    }
    void saludo()
    {
        Console.WriteLine("hola2 " + nombre);

    }
    public static void Main()
    {
      Prueba objeto1 = new Prueba();
        objeto1.saludar();
        objeto1.saludo();

        Console.ReadKey();
    }

}

