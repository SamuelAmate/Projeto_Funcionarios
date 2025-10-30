using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;

namespace Funcionarios.Entidades
{
    internal class Funcionario
    {
        public string Nome { get; private set; }
        public double Salario { get; private set; }
        public double Aumento { get; protected set; }
        public double ValorAnual { get; protected set; }

        public Funcionario() { }

        public Funcionario(string nome, double salario, double aumento)
        {
            Nome = nome;
            Salario = salario;
            Aumento = aumento;
        }

        public void addAumento()
        {
            Salario += Aumento;
        }
            
        public void ganhoAnual()
        {
            ValorAnual = Salario * 12;
        }

        public void exibeDados()
        {
            ganhoAnual();
            Console.WriteLine("O nome do funcionário é:" +Nome +"\nO salário do funcionário é: "+Salario +"\nO ganho anual do funcionário é: "+ValorAnual);
        }


        public static void dadosFuncionario()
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
        }
    }
}
