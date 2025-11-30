using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var vendas = new List<Venda>
        {
            new Venda { Vendedor = "João Silva", Valor = 1200.50 },
            new Venda { Vendedor = "João Silva", Valor = 950.75 },
            new Venda { Vendedor = "João Silva", Valor = 1800.00 },
            new Venda { Vendedor = "João Silva", Valor = 1400.30 },
            new Venda { Vendedor = "João Silva", Valor = 1100.90 },
            new Venda { Vendedor = "João Silva", Valor = 1550.00 },
            new Venda { Vendedor = "João Silva", Valor = 1700.80 },
            new Venda { Vendedor = "João Silva", Valor = 250.30 },
            new Venda { Vendedor = "João Silva", Valor = 480.75 },
            new Venda { Vendedor = "João Silva", Valor = 320.40 },
            
            new Venda { Vendedor = "Maria Souza", Valor = 2100.40 },
            new Venda { Vendedor = "Maria Souza", Valor = 1350.60 },
            new Venda { Vendedor = "Maria Souza", Valor = 950.20 },
            new Venda { Vendedor = "Maria Souza", Valor = 1600.75 },
            new Venda { Vendedor = "Maria Souza", Valor = 1750.00 },
            new Venda { Vendedor = "Maria Souza", Valor = 1450.90 },
            new Venda { Vendedor = "Maria Souza", Valor = 400.50 },
            new Venda { Vendedor = "Maria Souza", Valor = 180.20 },
            new Venda { Vendedor = "Maria Souza", Valor = 90.75 },
            
            new Venda { Vendedor = "Carlos Oliveira", Valor = 800.50 },
            new Venda { Vendedor = "Carlos Oliveira", Valor = 1200.00 },
            new Venda { Vendedor = "Carlos Oliveira", Valor = 1950.30 },
            new Venda { Vendedor = "Carlos Oliveira", Valor = 1750.80 },
            new Venda { Vendedor = "Carlos Oliveira", Valor = 1300.60 },
            new Venda { Vendedor = "Carlos Oliveira", Valor = 300.40 },
            new Venda { Vendedor = "Carlos Oliveira", Valor = 500.00 },
            new Venda { Vendedor = "Carlos Oliveira", Valor = 125.75 },
            
            new Venda { Vendedor = "Ana Lima", Valor = 1000.00 },
            new Venda { Vendedor = "Ana Lima", Valor = 1100.50 },
            new Venda { Vendedor = "Ana Lima", Valor = 1250.75 },
            new Venda { Vendedor = "Ana Lima", Valor = 1400.20 },
            new Venda { Vendedor = "Ana Lima", Valor = 1550.90 },
            new Venda { Vendedor = "Ana Lima", Valor = 1650.00 },
            new Venda { Vendedor = "Ana Lima", Valor = 75.30 },
            new Venda { Vendedor = "Ana Lima", Valor = 420.90 },
            new Venda { Vendedor = "Ana Lima", Valor = 315.40 }
        };

        CalcularComissoes(vendas);
        Console.WriteLine("\nPressione qualquer tecla para sair...");
        Console.ReadKey();
    }

    static void CalcularComissoes(List<Venda> vendas)
    {
        Dictionary<string, (double totalVendas, double totalComissao)> comissoes = new();

        foreach (var venda in vendas)
        {
            double comissao = CalcularComissaoVenda(venda.Valor);
            
            if (!comissoes.ContainsKey(venda.Vendedor))
            {
                comissoes[venda.Vendedor] = (0, 0);
            }

            var (totalVendas, totalComissao) = comissoes[venda.Vendedor];
            comissoes[venda.Vendedor] = (totalVendas + venda.Valor, totalComissao + comissao);
        }

        Console.WriteLine("RELATÓRIO DE COMISSÕES");
        Console.WriteLine("======================");
        
        foreach (var kvp in comissoes)
        {
            Console.WriteLine($"\nVendedor: {kvp.Key}");
            Console.WriteLine($"Total de Vendas: R$ {kvp.Value.totalVendas:F2}");
            Console.WriteLine($"Total de Comissão: R$ {kvp.Value.totalComissao:F2}");
        }
    }

    static double CalcularComissaoVenda(double valor)
    {
        if (valor < 100.00) return 0.00;
        else if (valor < 500.00) return valor * 0.01;
        else return valor * 0.05;
    }
}

public class Venda
{
    public string Vendedor { get; set; } = string.Empty;
    public double Valor { get; set; }
}