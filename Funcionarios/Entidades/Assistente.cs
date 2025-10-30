using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;

namespace Funcionarios.Entidades
{
    internal class Assistente : Funcionario
    {
        public double Matricula { get; private set; }

        public Assistente(string nome, double salario, double aumento, double matricula)
            : base(nome, salario, aumento)
        {
            Matricula = matricula;
        }

        public void exibeDados()
        {
            ganhoAnual();
            Console.WriteLine("O nome do assistente é: " + Nome + "\nO salário do assistente é: " + Salario + "\nO número de matriculo do assistente é: "+ Matricula +"\nO ganho anual do assistente é: " + ValorAnual);
        }

        public static void dadosAssistente()
        {
            Console.WriteLine("Digite o nome do assistente:");
            string nome = Console.ReadLine();

            Console.WriteLine("Digite o número de matrícula do assistente:");
            double matricula = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

            Console.WriteLine("Digite o salário do assistente:");
            double salario = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

            Console.WriteLine("Digite o aumento do assistente:");
            double aumento = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

            Assistente x = new Assistente(nome, salario, aumento, matricula);

            x.addAumento();
            x.exibeDados();
        }
    }
}
