using System;

double[] temperaturas = new double[7]; 
double soma = 0;
double media;

Console.WriteLine("=== REGISTRO DE TEMPERATURAS SEMANAL ===");

for (int i = 0; i < temperaturas.Length; i++)
{
    Console.Write($"Digite a temperatura do Dia {i + 1}: ");
    temperaturas[i] = double.Parse(Console.ReadLine());
}

Console.WriteLine("\n=== CÁLCULO DA MÉDIA ===");

foreach (double temp in temperaturas)
{
    soma += temp;
}
media = soma / temperaturas.Length;

Console.WriteLine($"Média das temperaturas: {media:F1}°C\n");38

Console.WriteLine("=== DIAS ACIMA DA MÉDIA ===");
bool temAcima = false;
foreach (double temp in temperaturas)
{
    if (temp > media)
    {
        temAcima = true;
        Console.WriteLine($"- {temp:F1}°C (acima da média)");
    }
}

if (!temAcima)
    Console.WriteLine("Nenhum dia ficou acima da média!");

Console.ReadKey();
