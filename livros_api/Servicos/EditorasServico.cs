using livros_api.Banco_de_dados;
using livros_api.Dtos.Editoras;
using livros_api.Mensagens;
using livros_api.Models;
using livros_api.Servicos.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace livros_api.Servicos
{
    public class EditorasServico: IEditoras
    {
        private readonly LivrosContext _livros;
        private readonly ILogs _log;

        public EditorasServico(LivrosContext livros, ILogs log)
        {
            _livros = livros;
            _log = log;
        }


        private async Task<List<EditorasPesquisarDto>> ListarEditoras()
        {
            List<EditorasModel> editoras = await _livros.Editoras.ToListAsync();

            List<EditorasPesquisarDto> editoras2 = new List<EditorasPesquisarDto>();

            foreach(EditorasModel editora in editoras)
            {
                editoras2.Add(new EditorasPesquisarDto(editora.Id, editora.Nome));
            }

            return editoras2;
        }

        public async Task<Resposta<List<EditorasPesquisarDto>>> PesquisarEditoras()
        {
            Resposta<List<EditorasPesquisarDto>> resposta;

            try
            {
                List<EditorasPesquisarDto> editoras = await ListarEditoras();

                resposta = Resposta<List<EditorasPesquisarDto>>.Sucesso(editoras, EditorasMensagens.pesquisarEditoras);
            }
            catch
            {
                resposta = Resposta<List<EditorasPesquisarDto>>.FalhaCatch();
            }

            return resposta;
        }

        public async Task<Resposta<EditorasPesquisarDto>> PesquisarEditora(int id)
        {
            Resposta<EditorasPesquisarDto> resposta;

            try
            {
                EditorasModel? editora = await _livros.Editoras.FirstOrDefaultAsync(e => e.Id == id);

                if (editora == null)
                {
                    resposta = Resposta<EditorasPesquisarDto>.FalhaPesquisa(EditorasMensagens.editoraInexistente);
                }
                else
                {
                    resposta = Resposta<EditorasPesquisarDto>.Sucesso(new EditorasPesquisarDto(editora.Id, editora.Nome), EditorasMensagens.pesquisarEditora);
                }
            }
            catch(Exception erro)
            {
                await _log.Log(erro);

                resposta = Resposta<EditorasPesquisarDto>.FalhaCatch();
            }

            return resposta;
        }

        public async Task<Resposta<List<EditorasPesquisarDto>>> RegistrarEditora(EditorasRegistrarDto editora)
        {
            Resposta<List<EditorasPesquisarDto>> resposta;

            try
            {
                EditorasModel? editoraVerificar = await _livros.Editoras.FirstOrDefaultAsync(e => e.Nome == editora.Nome);

                if (editoraVerificar != null)
                {
                    resposta = Resposta<List<EditorasPesquisarDto>>.Falha(EditorasMensagens.editoraRepetida);
                }
                else
                {
                    await _livros.Editoras.AddAsync(new EditorasModel(editora.Nome));

                    await _livros.SaveChangesAsync();

                    List<EditorasPesquisarDto> editoras = await ListarEditoras();

                    resposta = Resposta<List<EditorasPesquisarDto>>.Sucesso(editoras, EditorasMensagens.editoraRegistrada);
                }
            }
            catch(Exception erro)
            {
                await _log.Log(erro);

                resposta = Resposta<List<EditorasPesquisarDto>>.FalhaCatch();
            }

            return resposta;
        }

        public async Task<Resposta<List<EditorasPesquisarDto>>> AtualizarEditora(EditorasAlterarDto editora)
        {
            Resposta<List<EditorasPesquisarDto>> resposta;

            try
            {
                EditorasModel? editoraAtualizar = await _livros.Editoras.FirstOrDefaultAsync(e => e.Id == editora.Id);

                if (editoraAtualizar == null)
                {
                    resposta = Resposta<List<EditorasPesquisarDto>>.FalhaPesquisa(EditorasMensagens.editoraInexistente);
                }
                else
                {
                    EditorasModel? editoraVerificar = await _livros.Editoras.FirstOrDefaultAsync(e => e.Nome == editora.Nome && e.Id != editora.Id);

                    if (editoraVerificar != null)
                    {
                        resposta = Resposta<List<EditorasPesquisarDto>>.Falha(EditorasMensagens.editoraRepetida);
                    }
                    else
                    {
                        editoraAtualizar.Nome = editora.Nome;

                        await _livros.SaveChangesAsync();

                        List<EditorasPesquisarDto> editoras = await ListarEditoras();

                        resposta = Resposta<List<EditorasPesquisarDto>>.Sucesso(editoras, EditorasMensagens.editoraAtualizada);
                    }
                }
            }
            catch(Exception erro)
            {
                await _log.Log(erro);

                resposta = Resposta<List<EditorasPesquisarDto>>.FalhaCatch();
            }

            return resposta;
        }

        public async Task<Resposta<List<EditorasPesquisarDto>>> RemoverEditora(int id)
        {
            Resposta<List<EditorasPesquisarDto>> resposta;

            try
            {
                EditorasModel? editora = await _livros.Editoras.FirstOrDefaultAsync(e => e.Id == id);

                if (editora == null)
                {
                    resposta = Resposta<List<EditorasPesquisarDto>>.FalhaPesquisa(EditorasMensagens.editoraInexistente);
                }
                else
                {
                    LivrosModel? livro = await _livros.Livros.FirstOrDefaultAsync(l => l.EditoraFk == id);

                    if (livro != null)
                    {
                        resposta = Resposta<List<EditorasPesquisarDto>>.Falha(EditorasMensagens.livroDependencia);
                    }
                    else
                    {
                        _livros.Editoras.Remove(editora);

                        await _livros.SaveChangesAsync();

                        List<EditorasPesquisarDto> editoras = await ListarEditoras();

                        resposta = Resposta<List<EditorasPesquisarDto>>.Sucesso(editoras, EditorasMensagens.editoraRemovida);
                    }               
                }
            }
            catch(Exception erro)
            {
                await _log.Log(erro);

                resposta = Resposta<List<EditorasPesquisarDto>>.FalhaCatch();
            }

            return resposta;
        }
    }
}
