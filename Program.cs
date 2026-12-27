Console.WriteLine("Minha carteira de investimentos");

Console.WriteLine("clayton");

Console.WriteLine("Qual moeda você comprou?");
string moeda = Console.ReadLine();
Console.WriteLine("Você comprou " + moeda);
Console.WriteLine("Quanto custou cada moeda?");
decimal preco = decimal.Parse(Console.ReadLine());
Console.WriteLine("Duas moedas custam " + (preco * 2));
