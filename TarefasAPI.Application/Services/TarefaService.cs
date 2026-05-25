using Azure.Core;
using System;
using System.Collections.Generic;
using System.Text;
using TarefasAPI.Application.DTOs;
using TarefasAPI.Application.Services.Interfaces;
using TarefasAPI.Domain.Entities;
using TarefasAPI.Domain.Repositories;

namespace TarefasAPI.Application.Services
{
    public class TarefaService : ITarefaService
    {
        private readonly ITarefaRepository _repository;

        public TarefaService(ITarefaRepository repository)
        {
            _repository = repository;
        }

        public async Task<TarefaResponseDTO> Create(CriarTarefaRequestDTO criarTarefaRequestDTO)
        {
            var tarefa = new Tarefa(criarTarefaRequestDTO.Titulo, criarTarefaRequestDTO.Descricao, criarTarefaRequestDTO.DataVencimento);
            Console.WriteLine($"[Domain] Tarefa criada com ID: {tarefa.Id} e Status: {tarefa.Status}");

            await _repository.AddAsync(tarefa);
            await _repository.SaveChangesAsync();

            return TarefaResponseDTO.FromEntity(tarefa);
        }

        public async Task<TarefaByIdResponseDTO> GetById(Guid id)
        {
            var tarefaEntity = await _repository.GetByGuidIdAsync(id);
            if (tarefaEntity == null)
                throw new Exception("Tarefa não encontrada");

            var mappedTarefa = TarefaByIdResponseDTO.FromEntity(tarefaEntity);

            return mappedTarefa;
        }

        public async Task<IEnumerable<TarefaResponseDTO>> GetAll()
        {
            var tarefas = await _repository.GetAllAsync();

            return tarefas.Select(tarefa => TarefaResponseDTO.FromEntity(tarefa));
        }

        public async Task<TarefaResponseDTO> Update(Guid id, AtualizarTarefaRequestDTO atualizarTarefaRequestDTO)
        {
            var tarefaEntity = await _repository.GetByGuidIdAsync(id);
            if (tarefaEntity == null)
                throw new Exception("Tarefa não encontrada");

            if (!string.IsNullOrWhiteSpace(atualizarTarefaRequestDTO.Titulo))
                tarefaEntity.AtualizarTitulo(atualizarTarefaRequestDTO.Titulo);

            if (!string.IsNullOrWhiteSpace(atualizarTarefaRequestDTO.Descricao))
                tarefaEntity.AtualizarDescricao(atualizarTarefaRequestDTO.Descricao);

            await _repository.UpdateAsync(tarefaEntity);
            await _repository.SaveChangesAsync();
            return TarefaResponseDTO.FromEntity(tarefaEntity);
        }

        public async Task DeleteTarefa(Guid id)
        {
            var tarefaEntity = await _repository.GetByGuidIdAsync(id);
            if (tarefaEntity == null)
            {
                throw new Exception("Tarefa não encontrada");
            }
            await _repository.DeleteAsync(id);
            await _repository.SaveChangesAsync();
        }
    }
}
