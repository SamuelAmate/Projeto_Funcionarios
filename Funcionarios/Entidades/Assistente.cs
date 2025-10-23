using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Funcionarios.Entidades
{
    internal class Assistente : Funcionario
    {
        public double Matricula { get; private set; }

        public Assistente() { }
        public Assistente(double matricula)
        {
            Matricula = matricula;
        }
        public void exibeDados()
        {
            ganhoAnual();
            Console.WriteLine("O nome do assistente é:" + Nome + "\nO salário do assistente é: " + Salario + "\nO ganho anual do assistente é: " + ValorAnual);
        }
    }
}
