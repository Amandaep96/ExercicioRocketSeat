using System.Globalization;

DateTime dataAtual= DateTime.Now; //pegar a data atual do sistema

Console.WriteLine(dataAtual.ToString("dddd d MMMM yyyy HH:mm:ss", new CultureInfo("pt-BR"))); //vai imprimir a data no formato dia da semana, dia mes por extenso ano horas:minutos:segundos

Console.WriteLine(dataAtual.ToString("dd/MM/yyyy")); //vai imprimir a data no formato dia/mes/ano

Console.WriteLine(dataAtual.ToString("HH")); //vai imprimir a hora no formato horas

Console.WriteLine(dataAtual.ToLongDateString());//vai imprimir a data com mes por extenso




