using System.ComponentModel.DataAnnotations;
using Vendinha.Core.Models;

namespace Vendinha.Models
{
    public class Cliente
    {
        public int Id { get; set; }

        [Required]
        public string NomeCompleto { get; set; }

        [Required]
        public string CPF { get; set; }

        [Required]
        public DateTime DataNascimento { get; set; }

        [EmailAddress]
        public string? Email { get; set; }

        public List<Divida> Dividas { get; set; } = new();

        public int Idade
        {
            get
            {
                var hoje = DateTime.Today;

                var idade = hoje.Year - DataNascimento.Year;

                if (DataNascimento.Date > hoje.AddYears(-idade))
                    idade--;

                return idade;
            }
        }
    }
}