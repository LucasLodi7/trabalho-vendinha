using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using Vendinha.Data;
using Vendinha.Models;

namespace Vendinha.Services
{
    public class ClienteService
    {
        private readonly VendinhaDbContext context;

        public ClienteService(
            VendinhaDbContext context)
        {
            this.context = context;
        }

        public bool Criar(
            Cliente cliente,
            out List<ValidationResult> erros)
        {
            var validation =
                new ValidationContext(cliente);

            erros = new List<ValidationResult>();

            Validator.TryValidateObject(
                cliente,
                validation,
                erros,
                true);

            if (context.Clientes
                .Any(c => c.CPF == cliente.CPF))
            {
                erros.Add(
                    new ValidationResult(
                        "CPF já cadastrado"));

                return false;
            }

            if (erros.Count > 0)
                return false;

            context.Clientes.Add(cliente);

            context.SaveChanges();

            return true;
        }

        public List<Cliente> Listar()
        {
            return [.. context.Clientes
                .Include(c => c.Dividas)
            .AsEnumerable()
            .OrderByDescending(c =>
                c.Dividas
                .Where(d => !d.Paga)
                .Sum(d => d.Valor))];
        }

        public Cliente? BuscarPorId(int id)
        {
            return context.Clientes
                .Include(c => c.Dividas)
                .FirstOrDefault(c => c.Id == id);
        }

        public void Remover(int id)
        {
            var cliente =
                context.Clientes
                .FirstOrDefault(c => c.Id == id);

            if (cliente != null)
            {
                context.Clientes.Remove(cliente);

                context.SaveChanges();
            }
        }
    }
}