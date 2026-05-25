using System;
using System.Collections.Generic;
using System.Text;
using TarefasAPI.Domain.Entities;

namespace TarefasAPI.Domain.Repositories
{
    public interface ITarefaRepository
    {
        Task AddAsync(Tarefa tarefa);
        Task<Tarefa?> GetByIdAsync(Guid id);
        Task<Tarefa?> GetByGuidIdAsync(Guid id);
        Task<IEnumerable<Tarefa>> GetAllAsync();
        Task UpdateAsync(Tarefa tarefa);
        Task DeleteAsync(Guid id);
        Task SaveChangesAsync();
    }
}
