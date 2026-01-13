using ControleGastos.Model.Exceptions;
using ControleGastos.Model.Models;

namespace ControleGastos.Model
{
    public class Pessoa
    {
        // Propridades
        public int Id { get; set; }
        public string Nome { get; set; }
        public int Idade { get; set; }

        public IEnumerable<Transacao> Transacoes { get; set; }

        public Pessoa(string nome, int idade)
        {
            ValidarPessoa(nome, idade);
        }
        public Pessoa(int id, string nome, int idade)
        {
            ValidarPessoa(nome, idade);
            Id = id;
        }

        // Validador proprio da entidade
        public void ValidarPessoa(string nome, int idade)
        {
            EntityException.When(string.IsNullOrEmpty(nome), "O nome da pessoa não pode ser vazio.");
            EntityException.When(nome.Length < 3, "O nome da pessoa deve ter no mínimo 3 caracteres.");
            EntityException.When(idade <= 0, "A idade da pessoa deve ser maior que zero.");

            Nome = nome;
            Idade = idade;
        }
    }
}
