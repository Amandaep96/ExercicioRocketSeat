using System.Globalization;

double numero1 = 0;
double numero2 = 0;
double resultado = 0;

Console.WriteLine("Digite um número:");

numero1 = double.Parse(Console.ReadLine(), CultureInfo.GetCultureInfo("PT-pt"));

Console.WriteLine("Digite outro número");

numero2 = double.Parse(Console.ReadLine(), CultureInfo.GetCultureInfo("PT-pt"));


//soma
resultado = numero1 + numero2;
Console.WriteLine($"O resultado da soma é: " + resultado);

//Subtração

resultado = numero1 - numero2;
Console.WriteLine($"O resultado da subtração é: " + resultado);

//Multiplicação
resultado = numero1 * numero2;
Console.WriteLine($"O resultado da multiplicação é: " + resultado);

//Divisão 

if (numero2 == 0)
{
    Console.WriteLine("Digite um número diferente de 0");
    numero2 = double.Parse(Console.ReadLine(), CultureInfo.GetCultureInfo("PT-pt"));
    resultado = numero1 / numero2;
}

Console.WriteLine($"O resultado da divisão  é: " + resultado);

//Média

resultado = (numero1 + numero2) / 2;
Console.WriteLine($"O resultado da média é: " + resultado);


