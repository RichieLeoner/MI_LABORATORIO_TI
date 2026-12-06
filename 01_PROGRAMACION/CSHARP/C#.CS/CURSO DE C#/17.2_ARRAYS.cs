// 17.2_ARRAYS

// int[] numeros = [20, 15, 18, 933, 650, 80, 2, 4, 96, 78];

// Console.WriteLine(numeros[0]);

int[] numeros = [20, 4, 18, 933, 650, 80, 2, 4, 96, 78];
string[] nombres = { "Juan", "Ana", "Antonio", "Samuel", "Elizabeth" };

Console.WriteLine($"Cantidad de elementos: {numeros.Length}");
Array.Sort(numeros);
Console.WriteLine($"Array organizado enteros: {string.Join(", ", numeros)}");
Array.Sort(nombres);
Console.WriteLine($"Array organizado nombres: {string.Join(", ", nombres)}");
Array.Reverse(numeros);
Console.WriteLine($"Array alrrevés: {string.Join(", ", numeros)}");
int posicion = Array.IndexOf(nombres, "Ana");
Console.WriteLine(posicion);
Array.Clear(nombres);
Console.WriteLine($"Array alrrevés: {string.Join(", ", numeros)}");
Array.Fill(numeros, 13);
Console.WriteLine($"Array llenado con 99: {string.Join(", ", numeros)}");