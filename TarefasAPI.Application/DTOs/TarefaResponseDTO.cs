using System;
using System.Collections.Generic;
using System.Text;
using TarefasAPI.Domain.Entities;

namespace TarefasAPI.Application.DTOs
{
    public class TarefaResponseDTO
    {
        public Guid Id { get; set; }
        public string Titulo { get; set; }
        public string Descricao { get; set; }
        public string Status { get; set; }
        public DateTime CriadoEm { get; set; }
        public DateTime? DataVencimento { get; set; }

        // Converte Entidade para DTO
        public static TarefaResponseDTO FromEntity(Tarefa tarefa)
        {
            return new TarefaResponseDTO
            {
                Id = tarefa.Id,
                Titulo = tarefa.Titulo,
                Descricao = tarefa.Descricao,
                Status = tarefa.Status.ToString(),
                CriadoEm = tarefa.CriadoEm,
                DataVencimento = tarefa.DataVencimento
            };
        }
    }
}
