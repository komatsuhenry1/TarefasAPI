using System;
using System.Collections.Generic;
using System.Text;
using TarefasAPI.Domain.Entities;

namespace TarefasAPI.Application.Services.Interfaces
{
    public interface ITokenService
    {
        string GerarToken(User user);
    }
}
