using System;
using System.Collections.Generic;
using System.Text;

namespace TarefasAPI.Application.DTOs
{
    public class CriarTarefaRequestDTO
    {
        public string Titulo { get; set; }
        public string Descricao { get; set; }
        public DateTime? DataVencimento { get; set; }
    }
}
