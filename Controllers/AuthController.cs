using Microsoft.AspNetCore.Mvc;
using ObraCircular.DTOs;
using ObraCircular.Services;

namespace ObraCircular.Controllers;

[ApiController, Route("api/auth")]
public class AuthController(AuthService auth) : ControllerBase
{
    [HttpPost("registrar")]
    public async Task<IActionResult> Registrar(RegistrarDto dto)
    {
        var (user, error) = await auth.Register(dto);
        if (error != null) return Conflict(new { mensagem = error });
        return Created("", new { user!.Id, user.Nome, user.Email, user.Perfil });
    }
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        var (token, error) = await auth.Login(dto);
        return error != null ? Unauthorized(new { mensagem = error }) : Ok(token);
    }
}
