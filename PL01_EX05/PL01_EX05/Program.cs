int opcao;
Console.WriteLine("Escolha a opção desejada:\n 1 - Diagnóstico\n 2 - Configuração\n 3 - Instalação");
if (!int.TryParse(Console.ReadLine(), out opcao) || opcao < 1 || opcao > 3)
{
    Console.WriteLine("Opção Inválida");
    return;
}

Console.WriteLine("Estudante (S/N):");
string estudante = Console.ReadLine()?.ToUpper() ?? string.Empty;
if (estudante != "S" && estudante != "N")
{
    Console.WriteLine("Opção Inválida");
    return;
}

Console.WriteLine("Urgente (S/N):");
string urgente = Console.ReadLine()?.ToUpper() ?? string.Empty;
if (urgente != "S" && urgente != "N")
{
    Console.WriteLine("Opção Inválida");
    return;
}

double preco = 0;

switch (opcao)
{
    case 1:
        preco = 18.00;
        Console.WriteLine("Serviço: Diagnóstico");
        break;

    case 2: 
        preco = 25.00;
        Console.WriteLine("Serviço: Configuração");
        break;



    case 3: 
        preco = 40.00;
        Console.WriteLine("Serviço: Instalação");
        break;
}

Console.WriteLine("Preço base:" +  preco + " EUR");


switch (estudante)
{
    case "S":
        Console.WriteLine("Desconto:" + (preco * 0.1) + " EUR");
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

Console.WriteLine("Total:" + (preco + (urgente == "S" ? 12.00 : 0) - (estudante == "S" ? preco * 0.1 : 0)) + " EUR");