// 15_Funciones

// PROGRAMA 4 — FUNCIONES (parámetros + retorno)

static int Sumar(int a, int b)
{
    return a + b; // devuelve resultado
}

static void Saludar(string nombre)
{
    Console.WriteLine("Hola " + nombre);
}

Console.WriteLine(Sumar(5, 3));
Saludar("Carlos");