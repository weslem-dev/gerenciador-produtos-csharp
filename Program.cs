using System;
using System.Collections.Generic;

class Produto
{
    public int Id { get; set; }
    public string Nome { get; set; }
    public int Quantidade { get; set; }
}

class Program
{
    static List<Produto> produtos = new List<Produto>();

    static void Main()
    {
        int opcao;

        do
        {
            Console.WriteLine("\n=== GERENCIADOR DE PRODUTOS ===");
            Console.WriteLine("1 - Adicionar produto");
            Console.WriteLine("2 - Listar produtos");
            Console.WriteLine("3 - Remover produto");
            Console.WriteLine("0 - Sair");
            Console.Write("Escolha: ");

            opcao = int.Parse(Console.ReadLine());

            switch (opcao)
            {
                case 1:
                    AdicionarProduto();
                    break;
                case 2:
                    ListarProdutos();
                    break;
                case 3:
                    RemoverProduto();
                    break;
                case 0:
                    Console.WriteLine("Encerrando...");
                    break;
                default:
                    Console.WriteLine("Opção inválida!");
                    break;
            }

        } while (opcao != 0);
    }

    static void AdicionarProduto()
    {
        Produto p = new Produto();

        Console.Write("ID: ");
        p.Id = int.Parse(Console.ReadLine());

        Console.Write("Nome: ");
        p.Nome = Console.ReadLine();

        Console.Write("Quantidade: ");
        p.Quantidade = int.Parse(Console.ReadLine());

        produtos.Add(p);
        Console.WriteLine("Produto adicionado com sucesso!");
    }

    static void ListarProdutos()
    {
        if (produtos.Count == 0)
        {
            Console.WriteLine("Nenhum produto cadastrado.");
            return;
        }

        foreach (var p in produtos)
        {
            Console.WriteLine($"ID: {p.Id} | Nome: {p.Nome} | Quantidade: {p.Quantidade}");
        }
    }

    static void RemoverProduto()
    {
        Console.Write("Informe o ID do produto: ");
        int id = int.Parse(Console.ReadLine());

        Produto produto = produtos.Find(p => p.Id == id);

        if (produto != null)
        {
            produtos.Remove(produto);
            Console.WriteLine("Produto removido.");
        }
        else
        {
            Console.WriteLine("Produto não encontrado.");
        }
    }
}
