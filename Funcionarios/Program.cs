using System.Globalization;
using Funcionarios.Entidades;

namespace Funcionarios
{
    internal class Program
    {
        static void Main(string[] args)
        {
           Funcionario.dadosFuncionario();
            Assistente.dadosAssistente();
            Tecnico.dadosTecnico();
            Administrativo.dadosAdministrativo();
        }
    }
}