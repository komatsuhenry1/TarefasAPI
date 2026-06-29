using System;
using System.Collections.Generic;
using System.Text;
using TarefasAPI.Domain.Entities;
using TarefasAPI.Domain.Repositories;
using TarefasAPI.Infraestructure.Data;
using Microsoft.EntityFrameworkCore;

namespace TarefasAPI.Infraestructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;

        public UserRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<User?> BuscarPorEmail(string email)
        {
            return await _context.Users
                .FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<User> BuscarPorId(Guid userId)
        {
            return await _context.Users.FindAsync(userId);
        }

        public async Task<IEnumerable<User>> BuscarTodosUsuarios()
        {
            return await _context.Users.ToListAsync();
        }

        public async Task Criar(User user)
        {
            await _context.Users.AddAsync(user);
        }

        public async Task Editar(User user)
        {
            _context.Users.Update(user);
        }

        public async Task Excluir(Guid userId)
        {
            //precisa passar o obj todo
            var usuario = await BuscarPorId(userId);
            if(usuario == null)
            {
                throw new Exception("Usuário não encontrado");
            }
            _context.Users.Remove(usuario);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
