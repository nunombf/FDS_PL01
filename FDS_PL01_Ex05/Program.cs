int opcao;
Console.WriteLine("Escolha a opção desejada:\n 1 - Diagnóstico\n 2 - Configuração\n 3 - Instalação");
if (!int.TryParse(Console.ReadLine(), out opcao) || opcao < 1 || opcao > 3)
{
    Console.WriteLine("Opção Inválida");
    return;
}

Console.WriteLine("Estudante (S/N):");
string estudante = Console.ReadLine() ?? "";
estudante = estudante.Trim();
estudante = estudante.ToUpperInvariant();
if (estudante != "S" && estudante != "N")
{
    Console.WriteLine("Resposta inválida: usa S ou N.");
    return;
}

Console.WriteLine("Urgente (S/N):");
string urgente = Console.ReadLine() ?? "";
urgente = urgente.Trim();
urgente = urgente.ToUpperInvariant();
if (urgente != "S" && urgente != "N")
{
    Console.WriteLine("Resposta inválida: usa S ou N.");
    return;
}

decimal preco = 0;

switch (opcao)
{
    case 1:
        preco = 18.00m;
        Console.WriteLine("Serviço: Diagnóstico");
        break;

    case 2: 
        preco = 25.00m;
        Console.WriteLine("Serviço: Configuração");
        break;



    case 3: 
        preco = 40.00m;
        Console.WriteLine("Serviço: Instalação");
        break;
}

Console.WriteLine("Preço base:" +  preco + " EUR");


switch (estudante)
{
    case "S":
        Console.WriteLine("Desconto:" + (preco * 0.1m) + " EUR");
        break;

    case "N":
        break;
}



switch (urgente)
{
    case "S":
        Console.WriteLine("Urgência: Urgência: 12,00 EUR");

        break;

    case "N":
        break;
}

Console.WriteLine($"Total: {preco + (urgente == "S" ? 12.00m : 0) - (estudante == "S" ? preco * 0.1m : 0):F2} EUR");

// Testes pedicdos no enunciado do exercicio concluidos com sucesso. Ajuda de sugestão na linha 77 de modo a aplicar os calculos.