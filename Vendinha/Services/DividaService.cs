using Vendinha.Core.Models;
using Vendinha.Data;
using Vendinha.Models;

namespace Vendinha.Services
{
    public class DividaService
    {
        private readonly VendinhaDbContext context;

        public DividaService(
            VendinhaDbContext context)
        {
            this.context = context;
        }

        public bool Criar(
            int clienteId,
            decimal valor,
            out string erro)
        {
            erro = "";

            var possuiDivida =
                context.Dividas.Any(d =>
                    d.ClienteId == clienteId
                    && !d.Paga);

            if (possuiDivida)
            {
                erro =
                    "Cliente já possui dívida em aberto";

                return false;
            }

            var divida = new Divida
            {
                ClienteId = clienteId,
                Valor = valor,
                Paga = false
            };

            context.Dividas.Add(divida);

            context.SaveChanges();

            return true;
        }

        public List<Divida> ListarPorCliente(
            int clienteId)
        {
            return context.Dividas
                .Where(d =>
                    d.ClienteId == clienteId)
                .ToList();
        }

        public void Pagar(int dividaId)
        {
            var divida =
                context.Dividas
                .FirstOrDefault(d =>
                    d.Id == dividaId);

            if (divida != null)
            {
                divida.Paga = true;

                divida.DataPagamento =
                    DateTime.Now;

                context.SaveChanges();
            }
        }
    }
}