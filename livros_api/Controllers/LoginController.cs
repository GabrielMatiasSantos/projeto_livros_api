using livros_api.Dtos.Administradores;
using livros_api.Metodos_Extensao;
using livros_api.Servicos.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace livros_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private readonly ILogin _login;

        public LoginController(ILogin login)
        {
            _login = login;
        }

        [HttpPost("autenticacao")]
        public async Task<IActionResult> Autenticacao(LoginDto login)
        {
            Resposta<string> resposta = await _login.AdministradorLogin(login);

            return this.Retornos(resposta);
        }
    }
}
