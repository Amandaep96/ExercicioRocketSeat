
Console.WriteLine("Digite a matrícula da sua viatura de 3 letras e 4 números (exemplo: ABC1234):");

string palavra = Console.ReadLine();
List<char> listaCaracteres = new List<char>(palavra.Substring(0, 3));
var placaVerdadeira = true;

foreach (char caractere in listaCaracteres)
{
    if (!char.IsLetter(caractere))
    {
        placaVerdadeira = false;
    }
}


List<char> listaNumeros = new List<char>(palavra.Substring(3, 4));

foreach (var numero in listaNumeros)
{
    if(!char.IsNumber(numero))
    {
        placaVerdadeira = false;
    }
}

if (placaVerdadeira)
{
    Console.WriteLine("A placa é válida");
}
else
{
    Console.WriteLine("A placa é inválida");
}











