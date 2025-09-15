string mensagem = "";


Console.WriteLine("Digite uma mensagem");
mensagem = Console.ReadLine();

Console.WriteLine(mensagem.Replace(" ", "").Length);