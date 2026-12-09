Console.WriteLine("Insira a opção:\n 1 - Computador\n 2 - Portátil\n 3 - Impressora ");
if(!int.TryParse(Console.ReadLine(), out int opcao))
{
    Console.WriteLine("Valor inválido, insira uma opção de 1 a 3");
    return;
}

switch(opcao)
{
    case 1:
        Console.WriteLine("1 - Computador");
        break;
    case 2:
        Console.WriteLine("2 - Portátil");
        break;
    case 3:
        Console.WriteLine("3 -Impressora");
        break;
    default:
        Console.WriteLine("Valor inválido, insira uma opção de 1 a 3");
        break;
}


// Testes pedicdos no enunciado do exercicio concluidos com sucesso.