using livros_api.Banco_de_dados;
using livros_api.Dtos.Autores;
using livros_api.Mensagens;
using livros_api.Models;
using livros_api.Servicos.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace livros_api.Servicos
{
    public class AutoresServico: IAutores
    {
        private readonly LivrosContext _livros;
        private readonly ILogs _log;

        public AutoresServico(LivrosContext livros, ILogs log)
        {
            _livros = livros;
            _log = log;
        }

        public async Task<List<AutoresPesquisarDto>> ListarAutores()
        {
            List<AutoresModel> autores = await _livros.Autores.ToListAsync();

            List<AutoresPesquisarDto> autores2 = new List<AutoresPesquisarDto>();

            foreach(AutoresModel autor in autores)
            {
                autores2.Add(new AutoresPesquisarDto(autor.Id, autor.Nome));
            }

            return autores2;
        }

        public async Task<Resposta<List<AutoresPesquisarDto>>> PesquisarAutores()
        {
            Resposta<List<AutoresPesquisarDto>> resposta;

            try
            {
                List<AutoresPesquisarDto> autores = await ListarAutores();

                resposta = Resposta<List<AutoresPesquisarDto>>.Sucesso(autores, AutoresMensagens.pesquisarAutores);
            }
            catch(Exception erro)
            {
                await _log.Log(erro);

                resposta = Resposta<List<AutoresPesquisarDto>>.FalhaCatch();
            }

            return resposta;
        }

        public async Task<Resposta<AutoresPesquisarDto>> PesquisarAutor(int id)
        {
            Resposta<AutoresPesquisarDto> resposta;

            try
            {
                AutoresModel? autor = await _livros.Autores.FirstOrDefaultAsync(a => a.Id == id);

                if (autor == null)
                {
                    resposta =  Resposta<AutoresPesquisarDto>.FalhaPesquisa(AutoresMensagens.autorInexistente);
                }
                else
                {
                    resposta = Resposta<AutoresPesquisarDto>.Sucesso(new AutoresPesquisarDto(autor.Id, autor.Nome), AutoresMensagens.autorEncontrado);
                }
            }
            catch(Exception erro)
            {
                await _log.Log(erro);

                resposta = Resposta<AutoresPesquisarDto>.FalhaCatch();
            }

            return resposta;
        }

        public async Task<Resposta<List<AutoresPesquisarDto>>> RegistrarAutor(AutoresRegistrarDto autor)
        {
            Resposta<List<AutoresPesquisarDto>> resposta;

            try
            {
                AutoresModel? autorVerificar = await _livros.Autores.FirstOrDefaultAsync(a => a.Nome == autor.Nome);

                if (autorVerificar != null)
                {
                    resposta = Resposta<List<AutoresPesquisarDto>>.Falha(AutoresMensagens.autorRepetido);
                }
                else
                {
                    await _livros.Autores.AddAsync(new AutoresModel(autor.Nome));

                    await _livros.SaveChangesAsync();

                    List<AutoresPesquisarDto> autores = await ListarAutores();

                    resposta = Resposta<List<AutoresPesquisarDto>>.Sucesso(autores, AutoresMensagens.autorRegistrado);
                }
            }
            catch(Exception erro)
            {
                await _log.Log(erro);

                resposta = Resposta<List<AutoresPesquisarDto>>.FalhaCatch();
            }

            return resposta;
        }

        public async Task<Resposta<List<AutoresPesquisarDto>>> AtualizarAutor(AutoresAlterarDto autor)
        {
            Resposta<List<AutoresPesquisarDto>> resposta;

            try
            {
                AutoresModel? autorAtualizar = await _livros.Autores.FirstOrDefaultAsync(a => a.Id == autor.Id);

                if (autorAtualizar == null)
                {
                    resposta = Resposta<List<AutoresPesquisarDto>>.FalhaPesquisa(AutoresMensagens.autorInexistente);
                }
                else
                {
                    AutoresModel? autorVerificar = await _livros.Autores.FirstOrDefaultAsync(a => a.Nome == autor.Nome && a.Id != autor.Id);

                    if (autorVerificar != null)
                    {
                        resposta = Resposta<List<AutoresPesquisarDto>>.Falha(AutoresMensagens.autorRepetido);
                    }
                    else
                    {
                        autorAtualizar.Nome = autor.Nome;

                        await _livros.SaveChangesAsync();

                        List<AutoresPesquisarDto> autores = await ListarAutores();

                        resposta =  Resposta<List<AutoresPesquisarDto>>.Sucesso(autores, AutoresMensagens.autorAtualizado);
                    }
                }
            }
            catch(Exception erro)
            {
                await _log.Log(erro);

                resposta = Resposta<List<AutoresPesquisarDto>>.FalhaCatch();
            }

            return resposta;
        }

        public async Task<Resposta<List<AutoresPesquisarDto>>> RemoverAutor(int id)
        {
            Resposta<List<AutoresPesquisarDto>> resposta;

            try
            {
                AutoresModel? autor = await _livros.Autores.FirstOrDefaultAsync(a => a.Id == id);

                if (autor == null)
                {
                    resposta = Resposta<List<AutoresPesquisarDto>>.FalhaPesquisa(AutoresMensagens.autorInexistente);
                }
                else
                {
                    LivrosModel? livro = await _livros.Livros.FirstOrDefaultAsync(l => l.AutorFk == id);

                    if (livro != null)
                    {
                        resposta = Resposta<List<AutoresPesquisarDto>>.Falha(AutoresMensagens.livroDependencia);
                    }
                    else
                    {
                        _livros.Autores.Remove(autor);

                        await _livros.SaveChangesAsync();

                        List<AutoresPesquisarDto> autores = await ListarAutores();

                        resposta = Resposta<List<AutoresPesquisarDto>>.Sucesso(autores, AutoresMensagens.autorRemovido);
                    }                   
                }
            }
            catch(Exception erro)
            {
                await _log.Log(erro);

                return Resposta<List<AutoresPesquisarDto>>.FalhaCatch();
            }

            return resposta;
        }
    }
}
