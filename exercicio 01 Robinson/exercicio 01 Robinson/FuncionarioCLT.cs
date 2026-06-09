class FuncionarioCLT : Funcionario
{
    public double Bonus;

    public void ReceberDadosCLT()
    {
        Console.WriteLine("\n--- Funcionário CLT ---");
        ReceberDados();

        Console.Write("Bônus: ");
        Bonus = Convert.ToDouble(Console.ReadLine());
    }

    public override double CalcularSalarioFinal()
    {
        return SalarioBase + Bonus;
    }

    public override void MostrarDados()
    {
        Console.WriteLine("\n=== Dados do Funcionário CLT ===");
        Console.WriteLine("Nome: " + Nome);
        Console.WriteLine("Cargo: " + Cargo);
        Console.WriteLine("Salário Base: R$ " + SalarioBase.ToString("F2"));
        Console.WriteLine("Bônus: R$ " + Bonus.ToString("F2"));
        Console.WriteLine("Salário Final: R$ " + CalcularSalarioFinal().ToString("F2"));
    }
}