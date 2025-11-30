using System;

class Program
{
    static void Main()
    {
        try
        {
            Console.WriteLine("-------------------------------------------------");
            Console.WriteLine("CALCULADORA DE JUROS");
            Console.WriteLine("2,5% de juros ao dia para pagamentos atrasados.\n");
            Console.WriteLine("-------------------------------------------------");
            
            decimal valor = LerDecimal("Valor: R$ ");
            DateTime vencimento = LerData("Vencimento (dd/mm/aaaa): ");
            
            CalcularJuros(valor, vencimento);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro: {ex.Message}");
        }
        
        Console.WriteLine("\nPressione ENTER para sair...");
        Console.ReadLine();
    }
    
    static decimal LerDecimal(string mensagem)
    {
        while (true)
        {
            Console.Write(mensagem);
            string input = Console.ReadLine();
            
            if (decimal.TryParse(input, out decimal resultado) && resultado > 0)
                return resultado;
                
            Console.WriteLine("Valor inválido!");
        }
    }
    
    static DateTime LerData(string mensagem)
    {
        while (true)
        {
            Console.Write(mensagem);
            string input = Console.ReadLine();
            
            if (DateTime.TryParse(input, out DateTime resultado))
                return resultado;
                
            Console.WriteLine("Data inválida! Use o formato (dia/mês/ano), não esqueça das / .");
        }
    }
    
    static void CalcularJuros(decimal valor, DateTime vencimento)
    {
        DateTime hoje = DateTime.Today;
        int diasAtraso = (hoje - vencimento).Days;
        
        Console.WriteLine($"\n=+= RESULTADO =+=");
        Console.WriteLine();
        Console.WriteLine($"Valor: R$ {valor:F2}");
        Console.WriteLine();
        Console.WriteLine($"Vencimento: {vencimento:dd/MM/yyyy}");
        Console.WriteLine();
        Console.WriteLine($"Hoje: {hoje:dd/MM/yyyy}");
        Console.WriteLine();
        Console.WriteLine($"Dias em atraso: {diasAtraso}");
        
        if (diasAtraso > 0)
        {
            decimal juros = valor * 0.025m * diasAtraso;
            decimal total = valor + juros;
            
            Console.WriteLine($"Juros (2,5% ao dia): R$ {juros:F2}");
            Console.WriteLine();
            Console.WriteLine($"TOTAL: R$ {total:F2}");
        }
        else
        {
            Console.WriteLine($"TOTAL: R$ {valor:F2} (sem juros)");
        }
    }
}