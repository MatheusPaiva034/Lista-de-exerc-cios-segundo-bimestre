class Program
{
    static void Main(string[] args)
    {
        FuncionarioCLT clt = new FuncionarioCLT();
        FuncionarioComissionado comissionado = new FuncionarioComissionado();

        clt.ReceberDadosCLT();
        comissionado.ReceberDadosComissionado();

        clt.MostrarDados();
        comissionado.MostrarDados();

        Console.ReadKey();
    }
}