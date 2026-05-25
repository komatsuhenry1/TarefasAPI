using System;
using System.Collections.Generic;
using System.Text;
using TarefasAPI.Domain.Entities;

namespace TarefasAPI.Application.DTOs
{
    public class AtualizarTarefaRequestDTO
    {
        public string Titulo { get; set; }
        public string Descricao { get; set; }
        public TarefaStatus Status { get; set; }
        public DateTime? DataVencimento { get; set; }
    }
}
