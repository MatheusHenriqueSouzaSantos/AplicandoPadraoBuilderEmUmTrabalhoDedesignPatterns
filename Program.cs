using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AplicandoPadraoBuilder
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Pessoa pessoaUm= new BuilderPessoa()
            .SetNome("joão")
            .SetIdade(18)
            .SetCpf("11111111111")
            .SetCasado(true)
            .Build();

            Console.WriteLine(pessoaUm.Nome);
            Console.WriteLine(pessoaUm.Idade);
            Console.WriteLine(pessoaUm.Cpf);
            Console.WriteLine(pessoaUm.Casado);

        }
    }
}
