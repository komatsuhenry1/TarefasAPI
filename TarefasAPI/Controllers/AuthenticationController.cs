using Microsoft.AspNetCore.Mvc;
using TarefasAPI.Application.DTOs;
using TarefasAPI.Application.Services.Interfaces;

namespace TarefasAPI.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class AuthenticationController : ControllerBase
{
    private readonly IAuthenticationService _authenticationService;

    public AuthenticationController(IAuthenticationService authenticationService)
    {
        _authenticationService = authenticationService;
    }

    [HttpPost("cadastrar")]
    public async Task<IActionResult> CadastrarUser([FromBody] CadastrarUserRequestDTO cadastrarUserRequestDTO)
    {
        var user = await _authenticationService.Cadastrar(cadastrarUserRequestDTO);
        return CreatedAtAction(nameof(CadastrarUser), new { id = user.Id }, user);
    }

    [HttpPost("login")]
    public async Task<IActionResult> LoginUser([FromBody] LoginUserRequestDTO loginUserRequestDTO)
    {
        var token = await _authenticationService.Login(loginUserRequestDTO);
        return Ok(token);
    }
}
