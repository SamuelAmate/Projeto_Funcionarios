using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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

    }
}
