using livros_api.Dtos.Administradores;
using livros_api.Metodos_Extensao;
using livros_api.Servicos;
using livros_api.Servicos.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace livros_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdministradoresController : ControllerBase
    {
        private readonly IAdministradores _administradores;
        
        public AdministradoresController(IAdministradores administradores)
        {
            _administradores = administradores;
        }


        [HttpGet("BuscarAdministradores")]
        [Authorize]
        public async Task<IActionResult> PesquisarAdministradores()
        {
            Resposta<List<AdministradoresPesquisarDto>> resposta = await _administradores.PesquisarAdministradores();

            return this.Retornos(resposta);
        }

        [HttpGet("BuscarAdministrador/{id}")]
        [Authorize]
        public async Task<IActionResult> PesquisarAdministrador(int id)
        {
            Resposta<AdministradoresPesquisarDto> resposta = await _administradores.PesquisarAdministrador(id);

            return this.Retornos(resposta);
        }

        [HttpPost("RegistrarAdministrador")]
        [Authorize]
        public async Task<IActionResult> RegistrarAdministrador(AdministradoresRegistrarDto administrador)
        {
            Resposta<List<AdministradoresPesquisarDto>> resposta = await _administradores.RegistrarAdministrador(administrador);

            return this.Retornos(resposta);
        }


        [HttpPut("AtualizarAdministrador")]
        [Authorize]
        public async Task<IActionResult> AtualizarAdministrador(AdministradoresAlterarDto administrador)
        {
            Resposta<List<AdministradoresPesquisarDto>> resposta = await _administradores.AtualizarAdministrador(administrador);

            return this.Retornos(resposta);
        }

        [HttpDelete("RemoverAdministrador/{id}")]
        [Authorize]
        public async Task<IActionResult> RemoverAdministrador(int id)
        {
            Resposta<List<AdministradoresPesquisarDto>> resposta = await _administradores.RemoverAdministrador(id);

            return this.Retornos(resposta);
        }
    }
}
