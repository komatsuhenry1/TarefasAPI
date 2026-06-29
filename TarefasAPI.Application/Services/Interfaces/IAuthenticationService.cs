using System;
using System.Collections.Generic;
using System.Text;
using TarefasAPI.Application.DTOs;

namespace TarefasAPI.Application.Services.Interfaces
{
    public interface IAuthenticationService
    {
        Task<CadastrarUserResponseDTO> Cadastrar(CadastrarUserRequestDTO cadastrarUserRequestDTO);
        Task<LoginUserResponseDTO> Login(LoginUserRequestDTO loginUserRequestDTO);
    }
}
