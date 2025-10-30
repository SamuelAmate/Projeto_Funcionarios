using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;

namespace Funcionarios.Entidades
{
    internal class Administrativo : Funcionario
    {
        public string Turno { get; private set; }

        public Administrativo(string nome, double salario, double aumento, string turno)
            : base(nome, salario, aumento)
        {
            Turno = turno;
        }

        public void exibeDados()
        {
            ganhoAnual();
            Console.WriteLine("O nome do administrativo é: " + Nome + "\nO salário do administrativo é: " + Salario + "\nO turno administrativo é: " + Turno + "\nO ganho anual do administrativo é: " + ValorAnual);
        }

        public static void dadosAdministrativo()
        {
            Console.WriteLine("Digite o nome do administrativo:");
            string nome = Console.ReadLine();

            Console.WriteLine("Digite o turno do administrativo:");
            string turno = Console.ReadLine();

            Console.WriteLine("Digite o salário do administrativo:");
            double salario = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

            Console.WriteLine("Digite o aumento do administrativo:");
            double aumento = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

            Administrativo x = new Administrativo(nome, salario, aumento, turno);

            x.addAumento();
            x.exibeDados();
        }
    }
}
