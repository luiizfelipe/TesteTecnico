using System;
using System.Threading.Tasks;

namespace TesteTecnico
{
    public class Controller
    {

        private Controller() { }

        public async Task<ActionResult<Orcamento>> CadastrarOrcamento(CriarOrcamentoDTO criarOrcamentoDTO)
        {
            try
            {
                decimal totalOrcamento = 0;
                foreach(var item in criarOrcamentoDTO.Itens)
                {
                    totalOrcamento += (item.Quantidade * item.ValorUnitario);
                }

                Orcamento orcamento = new Orcamento
                {
                    ID = new Random().Next(1, 1000), // Simulando um ID gerado
                    NomeOrcamento = $"Orçamento para Cliente {criarOrcamentoDTO.ClienteId}",
                    TotalOrcamento = totalOrcamento
                };
                return orcamento;
            }
            catch (Exception ex)
            {
                //Logging do erro normalmente
                throw new Exception(ex.Message);
            }
        }

    }
}
