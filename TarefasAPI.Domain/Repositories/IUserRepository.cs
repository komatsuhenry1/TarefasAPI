using System;
using System.Collections.Generic;
using System.Text;
using TarefasAPI.Domain.Entities;


namespace TarefasAPI.Domain.Repositories
{
    public interface IUserRepository
    {
        Task Criar(User user);
        Task<User> BuscarPorId(Guid userId);
        Task<User?> BuscarPorEmail(string email);
        Task<IEnumerable<User>> BuscarTodosUsuarios();
        Task Editar(User user);
        Task Excluir(Guid userId);
        Task SaveChangesAsync();
    }
}
