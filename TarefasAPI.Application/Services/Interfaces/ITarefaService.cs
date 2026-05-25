using System;
using System.Collections.Generic;
using System.Text;
using TarefasAPI.Application.DTOs;

namespace TarefasAPI.Application.Services.Interfaces
{
    public interface ITarefaService
    {
        Task<TarefaResponseDTO> Create(CriarTarefaRequestDTO criarTarefaRequestDTO);
        Task<TarefaByIdResponseDTO> GetById(Guid id);
        Task<IEnumerable<TarefaResponseDTO>> GetAll();
        Task<TarefaResponseDTO> Update(Guid id, AtualizarTarefaRequestDTO atualizarTarefaRequestDTO);
        Task DeleteTarefa(Guid id);
    }
}
