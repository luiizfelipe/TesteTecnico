using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TesteTecnico.DTO
{
    public class ItemDTO
    {
        [Required(ErrorMessage = "Descrição é obrigatória")]
        public string Descricao { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "Quantidade deve ser maior que 0")]
        public int Quantidade { get; set; }
        [Range(0.01, double.MaxValue, ErrorMessage = "ValorUnitario deve ser maior que 0")]
        public decimal ValorUnitario { get; set; }
    }
}
