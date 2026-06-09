using System;

class Funcionario
{
    public string Nome;
    public string Cargo;
    public double SalarioBase;

    public virtual void ReceberDados()
    {
        Console.Write("Nome: ");
        Nome = Console.ReadLine();

        Console.Write("Cargo: ");
        Cargo = Console.ReadLine();

        Console.Write("Salário Base: ");
        SalarioBase = Convert.ToDouble(Console.ReadLine());
    }

    public virtual double CalcularSalarioFinal()
    {
        return SalarioBase;
    }

    public virtual void MostrarDados()
    {
        Console.WriteLine("\nNome: " + Nome);
        Console.WriteLine("Cargo: " + Cargo);
        Console.WriteLine("Salário Final: R$ " + CalcularSalarioFinal().ToString("F2"));
    }
}
