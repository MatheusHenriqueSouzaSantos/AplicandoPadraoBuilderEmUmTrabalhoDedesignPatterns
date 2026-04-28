using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AplicandoPadraoBuilder
{
    public class BuilderPessoa
    {
        Pessoa Pessoa = new Pessoa();

        public BuilderPessoa SetNome(string nome)
        {
            Pessoa.Nome = nome;
            return this;
        }

        public BuilderPessoa SetIdade(int idade)
        {
            Pessoa.Idade = idade;
            return this;
        }

        public BuilderPessoa SetCpf(string cpf)
        {
            Pessoa.Cpf = cpf;
            return this;
        }

        public BuilderPessoa SetCasado(bool casado)
        {
            Pessoa.Casado = casado;
            return this;
        }

        public Pessoa Build()
        {
            Pessoa pessoaARetornar = Pessoa;
            Pessoa=new Pessoa();
            return pessoaARetornar;
        }
    }
}
