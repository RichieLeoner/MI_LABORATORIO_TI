// 14_ BUCLES_BREAK - CONTINUE

for (int f = 0; f <= 10; f+=2)
{
    if (f == 6)
    {
    continue;
    }
    Console.WriteLine("vuelta: " + f);
}


int f = 0;
while (f < 10)
{
    Console.WriteLine("vuelta: " + f);
    f++;
    if (f == 4)
    {
    break;
    }
}