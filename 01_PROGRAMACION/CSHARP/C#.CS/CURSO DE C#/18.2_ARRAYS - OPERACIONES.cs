// 18.2_ARRAYS - OPERACIONES

int[] array1 = [10, 20, 30, 40];
int[] array2 = [1, 2, 3, 4];
int[] suma = new int[4];

for (int f = 0; f < array1.Length; f++)
{
    suma[f] = array1[f] + array2[f];
}

Console.WriteLine("Suma: " + string.Join(", ", suma));