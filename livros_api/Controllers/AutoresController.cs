using livros_api.Dtos.Autores;
using livros_api.Metodos_Extensao;
using livros_api.Servicos.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace livros_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AutoresController : ControllerBase
    {
        private readonly IAutores _autores;

        public AutoresController(IAutores autores)
        {
            _autores = autores;
        }

        [HttpGet("buscarAutores")]
        [Authorize]
        public async Task<IActionResult> PesquisarAutores()
        {
            Resposta<List<AutoresPesquisarDto>> resposta = await _autores.PesquisarAutores();

            return this.Retornos(resposta);
        }

        [HttpGet("buscarAutor/{id}")]
        [Authorize]
        public async Task<IActionResult> PesquisarAutor(int id)
        {
            Resposta<AutoresPesquisarDto> resposta = await _autores.PesquisarAutor(id);

            return this.Retornos(resposta);
        }

        [HttpPost("registrarAutor")]
        [Authorize]
        public async Task<IActionResult> RegistrarAutor(AutoresRegistrarDto autor)
        {
            Resposta<List<AutoresPesquisarDto>> resposta = await _autores.RegistrarAutor(autor);

            return this.Retornos(resposta);
        }

        [HttpPatch("atualizarAutor")]
        [Authorize]
        public async Task<IActionResult> AtualizarAutor(AutoresAlterarDto autor)
        {
            Resposta<List<AutoresPesquisarDto>> resposta = await _autores.AtualizarAutor(autor);

            return this.Retornos(resposta);
        }

        [HttpDelete("removerAutor/{id}")]
        [Authorize]
        public async Task<IActionResult> RemoverAutor(int id)
        {
            Resposta<List<AutoresPesquisarDto>> resposta = await _autores.RemoverAutor(id);

            return this.Retornos(resposta);
        }
    }
}
