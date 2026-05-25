using System;
using System.Collections.Generic;
using System.Text;
using TarefasAPI.Domain.Entities;

namespace TarefasAPI.Application.DTOs
{
    public class TarefaByIdResponseDTO
    {
        public Guid Id { get; set; }
        public string Titulo { get; set; }
        public string Descricao { get; set; }
        public string Status { get; set; }
        public DateTime? DataVencimento { get; set; }

        // Converte Entidade para DTO
        public static TarefaByIdResponseDTO FromEntity(Tarefa tarefa)
        {
            return new TarefaByIdResponseDTO
            {
                Id = tarefa.Id,
                Titulo = tarefa.Titulo,
                Descricao = tarefa.Descricao,
                Status = tarefa.Status.ToString(),
                DataVencimento = tarefa.DataVencimento
            };
        }
    }
}
