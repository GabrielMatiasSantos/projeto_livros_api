using livros_api.Dtos.Autores;
using livros_api.Dtos.Editoras;
using livros_api.Metodos_Extensao;
using livros_api.Servicos.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace livros_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EditorasController : ControllerBase
    {
        private readonly IEditoras _editoras;

        public EditorasController(IEditoras editoras)
        {
            _editoras = editoras;
        }


        [HttpGet("buscarEditoras")]
        [Authorize]
        public async Task<IActionResult> PesquisarEditoras()
        {
            Resposta<List<EditorasPesquisarDto>> resposta = await _editoras.PesquisarEditoras();

            return this.Retornos(resposta);
        }

        [HttpGet("buscarEditora/{id}")]
        [Authorize]
        public async Task<IActionResult> PesquisarEditora(int id)
        {
            Resposta<EditorasPesquisarDto> resposta = await _editoras.PesquisarEditora(id);

            return this.Retornos(resposta);
        }

        [HttpPost("registrarEditora")]
        [Authorize]
        public async Task<IActionResult> RegistrarEditora(EditorasRegistrarDto editora)
        {
            Resposta<List<EditorasPesquisarDto>> resposta = await _editoras.RegistrarEditora(editora);

            return this.Retornos(resposta);
        }

        [HttpPatch("atualizarEditora")]
        [Authorize]
        public async Task<IActionResult> AtualizarEditora(EditorasAlterarDto editora)
        {
            Resposta<List<EditorasPesquisarDto>> resposta = await _editoras.AtualizarEditora(editora);

            return this.Retornos(resposta);
        }

        [HttpDelete("removerEditora/{id}")]
        [Authorize]
        public async Task<IActionResult> RemoverEditora(int id)
        {
            Resposta<List<EditorasPesquisarDto>> resposta = await _editoras.RemoverEditora(id);

            return this.Retornos(resposta);
        }
    }
}
