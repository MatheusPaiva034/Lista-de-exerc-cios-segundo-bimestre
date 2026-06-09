class FuncionarioComissionado : Funcionario
{
    public double TotalVendas;
    public double PercentualComissao;

    public void ReceberDadosComissionado()
    {
        Console.WriteLine("\n--- Funcionário Comissionado ---");
        ReceberDados();

        Console.Write("Total de Vendas: ");
        TotalVendas = Convert.ToDouble(Console.ReadLine());

        Console.Write("Percentual de Comissão (%): ");
        PercentualComissao = Convert.ToDouble(Console.ReadLine());
    }

    public override double CalcularSalarioFinal()
    {
        return SalarioBase + (TotalVendas * PercentualComissao / 100);
    }

    public override void MostrarDados()
    {
        Console.WriteLine("\n=== Dados do Funcionário Comissionado ===");
        Console.WriteLine("Nome: " + Nome);
        Console.WriteLine("Cargo: " + Cargo);
        Console.WriteLine("Salário Base: R$ " + SalarioBase.ToString("F2"));
        Console.WriteLine("Total de Vendas: R$ " + TotalVendas.ToString("F2"));
        Console.WriteLine("Percentual de Comissão: " + PercentualComissao + "%");
        Console.WriteLine("Salário Final: R$ " + CalcularSalarioFinal().ToString("F2"));
    }
}
