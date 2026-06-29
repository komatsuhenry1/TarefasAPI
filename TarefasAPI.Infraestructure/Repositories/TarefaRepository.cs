using System;
using System.Collections.Generic;
using System.Text;
using TarefasAPI.Domain.Entities;
using TarefasAPI.Domain.Repositories;
using TarefasAPI.Infraestructure.Data;
using Microsoft.EntityFrameworkCore;

namespace TarefasAPI.Infraestructure.Repositories
{
    public class TarefaRepository : ITarefaRepository
    {
        private readonly AppDbContext _context;

        public TarefaRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Tarefa tarefa)
        {
            await _context.Tarefas.AddAsync(tarefa);
        }

        public async Task<Tarefa?> GetByIdAsync(Guid id)
        {
            return await _context.Tarefas.FindAsync(id);
        }

        public async Task<Tarefa?> GetByGuidIdAsync(Guid id)
        {
            return await _context.Tarefas.FindAsync(id);
        }

        public async Task<IEnumerable<Tarefa>> GetAllAsync()
        {
            return await _context.Tarefas.ToListAsync();
        }

        public async Task UpdateAsync(Tarefa tarefa)
        {
            _context.Tarefas.Update(tarefa);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var tarefa = await GetByIdAsync(id);

            if (tarefa == null)
                throw new Exception("Tarefa não encontrada");

            _context.Tarefas.Remove(tarefa);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
