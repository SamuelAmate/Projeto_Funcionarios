using System.Globalization;
using Funcionarios.Entidades;

namespace Funcionarios
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("Digite o nome do funcionário:");
            string nome = Console.ReadLine();

            Console.WriteLine("Digite o salário do funcionário:");
            double salario = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

            Console.WriteLine("Digite o aumento do funcionário:");
            double aumento = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

            // Criação do Funcionario
            Funcionario x = new Funcionario(nome, salario, aumento);

            x.addAumento();
            x.exibeDados();

            Console.ReadLine();
        }
    }
}