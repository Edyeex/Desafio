using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    private static List<Produto> estoque = new List<Produto>
    {
        new Produto { Codigo = 101, Descricao = "Caneta Azul", EstoqueAtual = 150 },
        new Produto { Codigo = 102, Descricao = "Caderno Universitário", EstoqueAtual = 75 },
        new Produto { Codigo = 103, Descricao = "Borracha Branca", EstoqueAtual = 200 },
        new Produto { Codigo = 104, Descricao = "Lápis Preto HB", EstoqueAtual = 320 },
        new Produto { Codigo = 105, Descricao = "Marcador de Texto Amarelo", EstoqueAtual = 90 }
    };

    private static List<Movimentacao> movimentacoes = new List<Movimentacao>();
    private static int idCounter = 1;

    static void Main()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== CONTROLE DE ESTOQUE ===");
            Console.WriteLine("1. Ver produtos");
            Console.WriteLine("2. Entrada no estoque");
            Console.WriteLine("3. Saída do estoque");
            Console.WriteLine("4. Ver movimentações");
            Console.WriteLine("5. Sair");
            Console.Write("Escolha: ");

            string opcao = Console.ReadLine();

            switch (opcao)
            {
                case "1": 
                    VerProdutos(); 
                break;
                
                case "2": 
                    FazerMovimentacao("Entrada"); 
                break;
                case "3":
                    FazerMovimentacao("Saída"); 
                break;
                case "4": 
                    VerMovimentacoes(); 
                break;
                case "5": 
                    return;
                default: Console.WriteLine("Opção inválida!"); break;
            }

            Console.WriteLine("\nPressione ENTER para continuar...");
            Console.ReadLine();
        }
    }

    static void VerProdutos()
    {
        Console.WriteLine("\n +=- PRODUTOS EM ESTOQUE -=+");
        foreach (var produto in estoque)
        {
            Console.WriteLine($"{produto.Codigo}: {produto.Descricao} - Estoque: {produto.EstoqueAtual}");
        }
    }

    static void FazerMovimentacao(string tipo)
    {
        Console.WriteLine($"\n--- {tipo.ToUpper()} NO ESTOQUE ---");
        VerProdutos();

        Console.Write("\nCódigo do produto: ");
        if (!int.TryParse(Console.ReadLine(), out int codigo))
        {
            Console.WriteLine("Código inválido!");
            return;
        }

        var produto = estoque.FirstOrDefault(p => p.Codigo == codigo);
        if (produto == null)
        {
            Console.WriteLine("Produto não encontrado!");
            return;
        }

        Console.Write("Quantidade: ");
        if (!int.TryParse(Console.ReadLine(), out int quantidade) || quantidade <= 0)
        {
            Console.WriteLine("Quantidade inválida!");
            return;
        }

        Console.Write("Descrição: ");
        string descricao = Console.ReadLine();

        
        if (tipo == "Saída" && quantidade > produto.EstoqueAtual)
        {
            Console.WriteLine($"Estoque insuficiente! Disponível: {produto.EstoqueAtual}");
            return;
        }

        
        int estoqueAnterior = produto.EstoqueAtual;
        
        if (tipo == "Entrada")
            produto.EstoqueAtual += quantidade;
        else
            produto.EstoqueAtual -= quantidade;

        
        var mov = new Movimentacao
        {
            Id = idCounter++,
            Data = DateTime.Now,
            Tipo = tipo,
            CodigoProduto = codigo,
            DescricaoProduto = produto.Descricao,
            Quantidade = quantidade,
            Descricao = descricao,
            EstoqueFinal = produto.EstoqueAtual
        };

        movimentacoes.Add(mov);

        Console.WriteLine($"\nMovimentação realizada!");
        Console.WriteLine($"ID: {mov.Id}");
        Console.WriteLine($"Produto: {produto.Descricao}");
        Console.WriteLine($"Estoque anterior: {estoqueAnterior}");
        Console.WriteLine($"Estoque final: {produto.EstoqueAtual}");
    }

    static void VerMovimentacoes()
    {
        Console.WriteLine("\n--- MOVIMENTAÇÕES ---");
        
        if (movimentacoes.Count == 0)
        {
            Console.WriteLine("Nenhuma movimentação registrada.");
            return;
        }

        foreach (var mov in movimentacoes)
        {
            Console.WriteLine($"[{mov.Id}] {mov.Data:dd/MM HH:mm} - {mov.Tipo} - {mov.DescricaoProduto} - Qtd: {mov.Quantidade} - Estoque: {mov.EstoqueFinal} - {mov.Descricao}");
        }
    }
}

public class Produto
{
    public int Codigo { get; set; }
    public string Descricao { get; set; }
    public int EstoqueAtual { get; set; }
}

public class Movimentacao
{
    public int Id { get; set; }
    public DateTime Data { get; set; }
    public string Tipo { get; set; }
    public int CodigoProduto { get; set; }
    public string DescricaoProduto { get; set; }
    public int Quantidade { get; set; }
    public string Descricao { get; set; }
    public int EstoqueFinal { get; set; }
}