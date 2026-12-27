using livros_api.Banco_de_dados;
using livros_api.Dtos;
using livros_api.Dtos.Livros;
using livros_api.Enumeradores;
using livros_api.Mensagens;
using livros_api.Models;
using livros_api.Servicos.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Formats.Asn1;

namespace livros_api.Servicos
{
    public class LivrosServico: ILivros
    {
        private readonly LivrosContext _livros;
        private readonly ILogs _log;

        public LivrosServico(LivrosContext livros, ILogs log)
        {
            _livros = livros;
            _log = log;
        }


        private async Task<List<LivrosPesquisarDto>> ListarLivros()
        {
            List<LivrosModel> livros = await _livros.Livros.ToListAsync();

            List<LivrosPesquisarDto> livros2 = new List<LivrosPesquisarDto>();

            foreach(LivrosModel livro in livros)
            {
                livros2.Add(new LivrosPesquisarDto(livro.Id, livro.Nome, livro.AutorFk, livro.DataPublicacao, livro.EditoraFk, livro.Categoria, livro.Idioma, livro.Descricao));
            }

            return livros2;
        }

        public async Task<Resposta<List<LivrosPesquisarDto>>> PesquisarLivros()
        {
            Resposta<List<LivrosPesquisarDto>> resposta;

            try
            {
                List<LivrosPesquisarDto> livros = await ListarLivros();

                resposta = Resposta<List<LivrosPesquisarDto>>.Sucesso(livros, LivrosMensagens.pesquisarLivros);
            }
            catch(Exception erro)
            {
                await _log.Log(erro);

                resposta = Resposta<List<LivrosPesquisarDto>>.FalhaCatch();
            }

            return resposta;
        }

        public async Task<Resposta<List<LivrosPesquisarDto>>> PesquisarLivrosAutor(int autor)
        {
            Resposta<List<LivrosPesquisarDto>> resposta;

            try
            {
                List<LivrosModel>  livros = await _livros.Livros.Where(l => l.AutorFk == autor).ToListAsync();

                if (livros.Count == 0)
                {
                    resposta = Resposta<List<LivrosPesquisarDto>>.FalhaPesquisa(LivrosMensagens.livroInexistente);
                }
                else
                {
                    List<LivrosPesquisarDto> livros2 = new List<LivrosPesquisarDto>();

                    foreach (LivrosModel livro in livros)
                    {
                        livros2.Add(new LivrosPesquisarDto(livro.Id, livro.Nome, livro.AutorFk, livro.DataPublicacao, livro.EditoraFk, livro.Categoria, livro.Idioma, livro.Descricao));
                    }

                    resposta = Resposta<List<LivrosPesquisarDto>>.Sucesso(livros2, LivrosMensagens.pesquisarLivros);
                }             
            }
            catch(Exception erro)
            {
                await _log.Log(erro);

                resposta = Resposta<List<LivrosPesquisarDto>>.FalhaCatch();
            }

            return resposta;
        }

        public async Task<Resposta<List<LivrosPesquisarDto>>> PesquisarLivroEdicoes(int autor, string livro)
        {
            Resposta<List<LivrosPesquisarDto>> resposta;

            try
            {
                List<LivrosModel> livros = await _livros.Livros.Where(l => l.AutorFk == autor && l.Nome == livro).OrderBy(l => l.DataPublicacao).ToListAsync();

                if (livros.Count == 0)
                {
                    resposta = Resposta<List<LivrosPesquisarDto>>.FalhaPesquisa(LivrosMensagens.livroInexistente);
                }
                else
                {
                    List<LivrosPesquisarDto> livros2 = new List<LivrosPesquisarDto>();

                    foreach (LivrosModel livro2 in livros)
                    {
                        livros2.Add(new LivrosPesquisarDto(livro2.Id, livro2.Nome, livro2.AutorFk, livro2.DataPublicacao, livro2.EditoraFk, livro2.Categoria, livro2.Idioma, livro2.Descricao));
                    }

                    resposta = Resposta<List<LivrosPesquisarDto>>.Sucesso(livros2, LivrosMensagens.pesquisarLivros);
                }            
            }
            catch(Exception erro)
            {
                await _log.Log(erro);

                resposta = Resposta<List<LivrosPesquisarDto>>.FalhaCatch();
            }

            return resposta;
        }


        public async Task<Resposta<LivrosPesquisarDto>> PesquisarLivro(int id)
        {
            Resposta<LivrosPesquisarDto> resposta;

            try
            {
                LivrosModel? livro = await _livros.Livros.FirstOrDefaultAsync(l => l.Id == id);

                if (livro == null)
                {
                    resposta = Resposta<LivrosPesquisarDto>.FalhaPesquisa(LivrosMensagens.livroInexistente);
                }
                else
                {
                    resposta = Resposta<LivrosPesquisarDto>.Sucesso(new LivrosPesquisarDto(livro.Id, livro.Nome, livro.AutorFk, livro.DataPublicacao, livro.EditoraFk, livro.Categoria, livro.Idioma, livro.Descricao), LivrosMensagens.livroEncontrado);
                }
            }
            catch(Exception erro)
            {
                await _log.Log(erro);

                resposta = Resposta<LivrosPesquisarDto>.FalhaCatch();
            }

            return resposta;
        }

        public async Task<Resposta<List<LivrosPesquisarDto>>> RegistrarLivro(LivrosRegistrarDto livro)
        {
            Resposta<List<LivrosPesquisarDto>> resposta;

            try
            {
                LivrosModel? livroVerificar = await _livros.Livros.FirstOrDefaultAsync(l => l.Nome == livro.Nome && l.AutorFk == livro.AutorFk && l.DataPublicacao == livro.DataPublicacao && livro.Idioma == l.Idioma);

                if (livroVerificar != null)
                {
                    resposta = Resposta<List<LivrosPesquisarDto>>.Falha(LivrosMensagens.livroRepetido);
                }
                else
                {
                    Categorias categoria = (Categorias)livro.Categoria;

                    if(Enum.IsDefined(categoria) == false)
                    {
                        resposta = Resposta<List<LivrosPesquisarDto>>.Falha(LivrosMensagens.categoriaInvalida);
                    }
                    else
                    {
                        Idiomas idioma = (Idiomas)livro.Idioma;

                        if (Enum.IsDefined(idioma) == false)
                        {
                            resposta = Resposta<List<LivrosPesquisarDto>>.Falha(LivrosMensagens.idiomaInvalido);
                        }
                        else
                        {
                            AutoresModel? livroAutor = await _livros.Autores.FirstOrDefaultAsync(a => a.Id == livro.AutorFk);

                            if (livroAutor == null)
                            {
                                resposta = Resposta<List<LivrosPesquisarDto>>.Falha(LivrosMensagens.autorRegistro);
                            }
                            else
                            {
                                EditorasModel? livroEditora = await _livros.Editoras.FirstOrDefaultAsync(e => e.Id == livro.EditoraFk);

                                if (livroEditora == null)
                                {
                                    resposta = Resposta<List<LivrosPesquisarDto>>.Falha(LivrosMensagens.editoraRegistro);
                                }
                                else
                                {
                                    await _livros.Livros.AddAsync(new LivrosModel(livro.Nome, livro.AutorFk, livro.DataPublicacao, livro.EditoraFk, livro.Categoria, livro.Idioma, livro.Descricao));

                                    await _livros.SaveChangesAsync();

                                    List<LivrosPesquisarDto> livros = await ListarLivros();

                                    resposta = Resposta<List<LivrosPesquisarDto>>.Sucesso(livros, LivrosMensagens.livroRegistrado);
                                }
                            }
                        }
                    }
                }
            }
            catch(Exception erro)
            {
                await _log.Log(erro);

                resposta = Resposta<List<LivrosPesquisarDto>>.FalhaCatch();
            }

            return resposta;
        }

        public async Task<Resposta<List<LivrosPesquisarDto>>> AtualizarLivro(LivrosAlterarDto livro)
        {
            Resposta<List<LivrosPesquisarDto>> resposta;

            try
            {
                LivrosModel? livroAtualizar = await _livros.Livros.FirstOrDefaultAsync(l => l.Id == livro.Id);

                if (livroAtualizar == null)
                {
                    resposta =  Resposta<List<LivrosPesquisarDto>>.FalhaPesquisa(LivrosMensagens.livroInexistente);
                }
                else
                {
                    LivrosModel? livroVerificar = await _livros.Livros.FirstOrDefaultAsync(l => l.Nome == livro.Nome && l.AutorFk == livro.AutorFk && l.DataPublicacao == livro.DataPublicacao && l.Idioma == livro.Idioma && l.Id != livro.Id);

                    if (livroVerificar != null)
                    {
                        resposta = Resposta<List<LivrosPesquisarDto>>.Falha(LivrosMensagens.livroRepetido);
                    }
                    else
                    {
                        Categorias categoria = (Categorias)livro.Categoria;

                        if (Enum.IsDefined(categoria) == false)
                        {
                            resposta = Resposta<List<LivrosPesquisarDto>>.Falha(LivrosMensagens.categoriaInvalida);
                        }
                        else
                        {
                            Idiomas idioma = (Idiomas)livro.Idioma;

                            if (Enum.IsDefined(idioma) == false)
                            {
                                resposta = Resposta<List<LivrosPesquisarDto>>.Falha(LivrosMensagens.idiomaInvalido);
                            }
                            else
                            {
                                AutoresModel? livroAutor = await _livros.Autores.FirstOrDefaultAsync(a => a.Id == livro.AutorFk);

                                if (livroAutor == null)
                                {
                                    resposta = Resposta<List<LivrosPesquisarDto>>.Falha(LivrosMensagens.autorRegistro);
                                }
                                else
                                {
                                    EditorasModel? livroEditora = await _livros.Editoras.FirstOrDefaultAsync(e => e.Id == livro.EditoraFk);

                                    if (livroEditora == null)
                                    {
                                        resposta = Resposta<List<LivrosPesquisarDto>>.Falha(LivrosMensagens.editoraRegistro);
                                    }
                                    else
                                    {
                                        livroAtualizar.Nome = livro.Nome;
                                        livroAtualizar.AutorFk = livro.AutorFk;
                                        livroAtualizar.DataPublicacao = livro.DataPublicacao;
                                        livroAtualizar.EditoraFk = livro.EditoraFk;
                                        livroAtualizar.Categoria = livro.Categoria;
                                        livroAtualizar.Idioma = livro.Idioma;
                                        livroAtualizar.Descricao = livro.Descricao;

                                        await _livros.SaveChangesAsync();

                                        List<LivrosPesquisarDto> livros = await ListarLivros();

                                        resposta = Resposta<List<LivrosPesquisarDto>>.Sucesso(livros, LivrosMensagens.livroAtualizado);
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch(Exception erro)
            {
                await _log.Log(erro);

                resposta = Resposta<List<LivrosPesquisarDto>>.FalhaCatch();
            }

            return resposta;
        }

        public async Task<Resposta<List<LivrosPesquisarDto>>> RemoverLivro(int id)
        {
            Resposta<List<LivrosPesquisarDto>> resposta;

            try
            {
                LivrosModel? livro = await _livros.Livros.FirstOrDefaultAsync(l => l.Id == id);

                if (livro == null)
                {
                    resposta = Resposta<List<LivrosPesquisarDto>>.FalhaPesquisa(LivrosMensagens.livroInexistente);
                }
                else
                {
                    _livros.Livros.Remove(livro);

                    await _livros.SaveChangesAsync();

                    List<LivrosPesquisarDto> livros = await ListarLivros();

                    resposta = Resposta<List<LivrosPesquisarDto>>.Sucesso(livros, LivrosMensagens.livroRemovido);
                }
            }
            catch(Exception erro)
            {
                await _log.Log(erro);

                resposta = Resposta<List<LivrosPesquisarDto>>.FalhaCatch();
            }

            return resposta;
        }
    }
}
