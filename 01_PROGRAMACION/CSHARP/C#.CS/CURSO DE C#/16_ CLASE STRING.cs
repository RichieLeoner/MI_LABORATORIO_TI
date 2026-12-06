// 16_ CLASE STRING

// string linea_exto = "@Hola a todos, bienvenidos al curso de C#"
//     + "\nEn este curso aprenderemos los fundamentos de C#"
//     + "\n¡Empecemos!";

string texto = "    HOLÁ A TODOS    ";
Console.WriteLine("Texto: " + texto);

Console.WriteLine($"Cantidad de caracteres: {texto.Length}");
Console.WriteLine($"En mayusculas: {texto.ToUpper()}");
Console.WriteLine($"En minusculas: {texto.ToLower()}");
Console.WriteLine($"Contiene(\"mundo\"): {texto.Contains("mundo")}");
Console.WriteLine($"Inicia con: {texto.StartsWith("HOLA")}");
Console.WriteLine($"Finaliza con: {texto.EndsWith("TODOS")}");
Console.WriteLine($"Posicion de: (\"LA\"): {texto.IndexOf("DO")}");
Console.WriteLine($"Subtexto(1,4): {texto.Substring(1,4)}");
Console.WriteLine($"Reemplazar(\"A TODOS\", \"MUNDO\"): {texto.Replace("A TODOS", "MUNDO")}");
Console.WriteLine($"Cortar espacios: {texto.Trim().Length}");