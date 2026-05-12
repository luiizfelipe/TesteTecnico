using System;
using System.Collections.Generic;
using TesteTecnico.DTO;
using System.ComponentModel.DataAnnotations;

namespace TesteTecnico
{
    public class CriarOrcamentoDTO
    {
        [Required(ErrorMessage = "ClienteId é obrigatório")]
        public int ClienteId { get; set; }

        [Required(ErrorMessage = "VeiculoId é obrigatório")]
        public int VeiculoId { get; set; }
        [Required(ErrorMessage = "Itens é obrigatório")]
        [MinLength(1, ErrorMessage = "Deve possuir ao menos 1 item")]
        public List<ItemDTO> Itens { get; set; }
    }

}
