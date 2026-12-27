using livros_api.Dtos;
using livros_api.Dtos.Livros;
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
    public class LivrosController : ControllerBase
    {
        private readonly ILivros _livros;

        public LivrosController(ILivros livros)
        {
            _livros = livros;
        }


        [HttpGet("buscarLivros")]
        [Authorize]
        public async Task<IActionResult> PesquisarLivros()
        {
            Resposta<List<LivrosPesquisarDto>> resposta = await _livros.PesquisarLivros();

            return this.Retornos(resposta);
        }

        [HttpGet("buscarLivro/{id}")]
        [Authorize]
        public async Task<IActionResult> PesquisarLivro(int id)
        {
            Resposta<LivrosPesquisarDto> resposta = await _livros.PesquisarLivro(id);

            return this.Retornos(resposta);
        }

        [HttpGet("buscarLivrosAutor/{autor}")]
        [Authorize]
        public async Task<IActionResult> PesquisarLivrosAutor(int autor)
        {
            Resposta<List<LivrosPesquisarDto>> resposta = await _livros.PesquisarLivrosAutor(autor);

            return this.Retornos(resposta);
        }

        [HttpGet("buscarLivroEdicoes/{autor}/{livro}")]
        [Authorize]
        public async Task<IActionResult> PesquisarLivroEdicoes(int autor, string livro)
        {
            Resposta<List<LivrosPesquisarDto>> resposta = await _livros.PesquisarLivroEdicoes(autor, livro);

            return this.Retornos(resposta);
        }

        [HttpPost("registrarLivro")]
        [Authorize]
        public async Task<IActionResult> RegistrarLivro(LivrosRegistrarDto livro)
        {
            Resposta<List<LivrosPesquisarDto>> resposta = await _livros.RegistrarLivro(livro);

            return this.Retornos(resposta);
        }

        [HttpPut("atualizarLivros")]
        [Authorize]
        public async Task<IActionResult> AtualizarLivro(LivrosAlterarDto livro)
        {
            Resposta<List<LivrosPesquisarDto>> resposta = await _livros.AtualizarLivro(livro);

            return this.Retornos(resposta);
        }

        [HttpDelete("removerLivro")]
        [Authorize]
        public async Task<IActionResult> RemoverLivro(int id)
        {
            Resposta<List<LivrosPesquisarDto>> resposta = await _livros.RemoverLivro(id);

            return this.Retornos(resposta);
        }
    }
}
