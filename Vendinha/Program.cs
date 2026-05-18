using System.Linq;
using Vendinha.Data;
using Vendinha.Models;
using Vendinha.Services;

var db = new VendinhaDbContext();

var clienteService =
    new ClienteService(db);

var dividaService =
    new DividaService(db);

bool rodando = true;

while (rodando)
{
    Console.Clear();

    Console.WriteLine("==== VENDINHA ====");
    Console.WriteLine();

    Console.WriteLine("1 - Cadastrar Cliente");
    Console.WriteLine("2 - Listar Clientes");
    Console.WriteLine("3 - Criar Dívida");
    Console.WriteLine("4 - Listar Dívidas");
    Console.WriteLine("5 - Pagar Dívida");
    Console.WriteLine("0 - Sair");

    var opcao = Console.ReadLine();


    try
    {
        switch (opcao)
        {
            case "1":

                Console.WriteLine("Nome:");

                var nome = Console.ReadLine();

                Console.WriteLine("CPF:");

                var cpf = Console.ReadLine();

                Console.WriteLine("Data nascimento:");

                var data =
                    DateTime.Parse(
                        Console.ReadLine());

                Console.WriteLine("Email:");

                var email = Console.ReadLine();

                var cliente = new Cliente
                {
                    NomeCompleto = nome,
                    CPF = cpf,
                    DataNascimento = data,
                    Email = email
                };

                var sucesso =
                    clienteService.Criar(
                        cliente,
                        out var erros);

                if (sucesso)
                {
                    Console.WriteLine(
                        "Cliente cadastrado com sucesso!");
                }
                else
                {
                    foreach (var item in erros)
                    {
                        Console.WriteLine(
                            item.ErrorMessage);
                    }
                }


                Console.ReadKey();

                break;

            case "2":

                var clientes =
                    clienteService.Listar();

                foreach (var c in clientes)
                {
                    var total =
                        c.Dividas
                         .Where(d => !d.Paga)
                         .AsEnumerable()
                         .Sum(d => d.Valor);

                    Console.WriteLine(
                        "========================");

                    Console.WriteLine(
                        $"ID: {c.Id}");

                    Console.WriteLine(
                        $"Nome: {c.NomeCompleto}");

                    Console.WriteLine(
                        $"CPF: {c.CPF}");

                    Console.WriteLine(
                        $"Idade: {c.Idade}");

                    Console.WriteLine(
                        $"Total Dívidas: R$ {total}");

                    Console.WriteLine(
                        "========================");
                }

                Console.ReadKey();

                break;

            case "3":

                Console.WriteLine(
                    "ID Cliente:");

                var clienteId =
                    int.Parse(Console.ReadLine());

                Console.WriteLine("Valor:");

                var valor =
                    decimal.Parse(Console.ReadLine());

                var criada =
                    dividaService.Criar(
                        clienteId,
                        valor,
                        out var erro);

                if (criada)
                {
                    Console.WriteLine(
                        "Dívida criada com sucesso!");
                }
                else
                {
                    Console.WriteLine(erro);
                }

                Console.ReadKey();

                break;

            case "4":

                Console.WriteLine(
                    "ID Cliente:");

                var id =
                    int.Parse(Console.ReadLine());

                var dividas =
                    dividaService
                    .ListarPorCliente(id);

                foreach (var d in dividas)
                {
                    Console.WriteLine(
                        $"ID: {d.Id}");

                    Console.WriteLine(
                        $"Valor: R$ {d.Valor}");

                    Console.WriteLine(
                        $"Paga: {d.Paga}");

                    Console.WriteLine(
                        $"Criação: {d.DataCriacao}");

                    Console.WriteLine(
                        "========================");
                }

                Console.ReadKey();

                break;

            case "5":

                Console.WriteLine(
                    "ID Dívida:");

                var dividaId =
                    int.Parse(Console.ReadLine());

                dividaService.Pagar(dividaId);

                Console.WriteLine(
                    "Dívida paga com sucesso!");

                Console.ReadKey();

                break;

            case "0":

                rodando = false;

                break;

            default:

                Console.WriteLine(
                    "Opção inválida, tente novamente!");

                Console.ReadKey();

                break;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine(
            $"Erro: {ex.Message}");

        Console.ReadKey();
    }
}