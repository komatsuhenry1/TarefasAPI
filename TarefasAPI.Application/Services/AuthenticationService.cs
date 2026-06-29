using System;
using System.Collections.Generic;
using System.Text;
using TarefasAPI.Application.DTOs;
using TarefasAPI.Application.Services.Interfaces;
using TarefasAPI.Domain.Entities;
using TarefasAPI.Domain.Repositories;

namespace TarefasAPI.Application.Services
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly IUserRepository _repository;
        private readonly ITokenService _tokenService;

        public AuthenticationService(IUserRepository repository, ITokenService tokenService)
        {
            _repository = repository;
            _tokenService = tokenService;
        }

        public async Task<CadastrarUserResponseDTO> Cadastrar(CadastrarUserRequestDTO dto)
        {
            var existente = await _repository.BuscarPorEmail(dto.Email);
            if (existente != null)
                throw new Exception("Já existe um usuário com este e-mail.");

            var hash = BCrypt.Net.BCrypt.HashPassword(dto.Password);
            var user = new User(dto.Name, dto.Email, hash);

            await _repository.Criar(user);
            await _repository.SaveChangesAsync();

            return new CadastrarUserResponseDTO
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email
            };
        }

        public async Task<LoginUserResponseDTO> Login(LoginUserRequestDTO dto)
        {
            var user = await _repository.BuscarPorEmail(dto.Email);

            if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
                throw new Exception("E-mail ou senha inválidos.");

            var token = _tokenService.GerarToken(user);

            return new LoginUserResponseDTO
            {
                Id = user.Id,
                Email = user.Email,
                Token = token
            };
        }
    }
}
