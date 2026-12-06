// 10-condicionales switch case

int nota =80;
string resultado = nota switch
{
    >= 80 => "Aprobado",
    >= 70 and <= 80 => "Aprobado por los pelos",
    _ => "Reprobado"
};

Console.WriteLine(resultado);