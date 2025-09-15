using System.Text;

string nome = " ";
string sobrenome = "";

Console.WriteLine("Digite seu nome");

nome = Console.ReadLine();

Console.WriteLine("Digite seu sobrenome");
sobrenome = Console.ReadLine();

StringBuilder texto = new StringBuilder();

texto.Append(nome);
texto.Append(' ');
texto.Append(sobrenome);

string resultado = texto.ToString();

Console.WriteLine(resultado);
