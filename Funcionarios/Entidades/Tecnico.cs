using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;

namespace Funcionarios.Entidades
{
    internal class Tecnico : Funcionario
    {
        public double Bonus_Salarial { get; private set; }

        public Tecnico(string nome, double salario, double aumento, double bonus_salarial)
            : base(nome, salario, aumento)
        {
            Bonus_Salarial = bonus_salarial;
        }

        public void ganhoAnual()
        {
            ValorAnual = (Salario + Bonus_Salarial) * 12;
        }

        public void exibeDados()
        {
            ganhoAnual();
            Console.WriteLine("O nome do tecnico é: " + Nome + "\nO salário do tecnico é: " + Salario + "\nO bônus do tecnico é: " + Bonus_Salarial + "\nO ganho anual do tecnico é: " + ValorAnual);
        }

        public static void dadosTecnico()
        {
            Console.WriteLine("Digite o nome do tecnico:");
            string nome = Console.ReadLine();

            Console.WriteLine("Digite o bônus do tecnico:");
            double matricula = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

            Console.WriteLine("Digite o salário do tecnico:");
            double salario = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

            Console.WriteLine("Digite o aumento do tecnico:");
            double aumento = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

            Tecnico x = new Tecnico(nome, salario, aumento, matricula);

            x.addAumento();
            x.exibeDados();
        }
    }
}
