// ==================================================
// BLOQUE 6: MANEJO DE EXCEPCIONES
// ==================================================

try
{
    // Código que puede generar error
    int numero = int.Parse(Console.ReadLine());
    Console.WriteLine($"Número ingresado: {numero}");
}
catch (FormatException)
{
    Console.WriteLine("Error: Debes ingresar un número válido.");
}
catch (Exception ex)
{
    Console.WriteLine($"Ocurrió un error: {ex.Message}");
}
finally
{
    // Este bloque siempre se ejecuta
    Console.WriteLine("Fin del bloque try-catch.");
}
