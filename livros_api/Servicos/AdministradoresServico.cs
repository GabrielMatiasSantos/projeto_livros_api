using livros_api.Banco_de_dados;
using livros_api.Dtos.Administradores;
using livros_api.Helpers;
using livros_api.Mensagens;
using livros_api.Models;
using livros_api.Servicos.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace livros_api.Servicos
{
    public class AdministradoresServico: IAdministradores
    {
        public readonly LivrosContext _livros;
        public readonly ILogs _log;

        public AdministradoresServico(LivrosContext livros, ILogs log)
        {
            this._livros = livros;
            _log = log;
        }

        public async Task<List<AdministradoresPesquisarDto>> ListarAdministradores()
        {
            List<AdministradoresModel> administradores = await _livros.Administradores.ToListAsync();

            List<AdministradoresPesquisarDto> administradores2 = new List<AdministradoresPesquisarDto>();

            foreach(AdministradoresModel administrador in administradores)
            {
                administradores2.Add(new AdministradoresPesquisarDto(administrador.Id, administrador.Nome, administrador.Email, administrador.SenhaHash, administrador.Salt));
            }

            return administradores2;
        }

        public async Task<Resposta<List<AdministradoresPesquisarDto>>> PesquisarAdministradores()
        {
            Resposta<List<AdministradoresPesquisarDto>> resposta;

            try
            {
                List<AdministradoresPesquisarDto> administradores = await ListarAdministradores();

                resposta = Resposta<List<AdministradoresPesquisarDto>>.Sucesso(administradores, AdministradoresMensagens.pesquisarAdministradores);
                    
            }
            catch(Exception erro)
            {
                await _log.Log(erro);

                resposta = Resposta<List<AdministradoresPesquisarDto>>.FalhaCatch();
            }

            return resposta;
        }

        public async Task<Resposta<AdministradoresPesquisarDto>> PesquisarAdministrador(int id)
        {
            Resposta<AdministradoresPesquisarDto> resposta;

            try
            {
                AdministradoresModel? administrador = await _livros.Administradores.FirstOrDefaultAsync(a => a.Id == id);

                if (administrador == null)
                {
                    resposta = Resposta<AdministradoresPesquisarDto>.FalhaPesquisa(AdministradoresMensagens.administradorInexistente);
                }
                else
                {
                    resposta = Resposta<AdministradoresPesquisarDto>.Sucesso(new AdministradoresPesquisarDto(administrador.Id, administrador.Nome, administrador.Email, administrador.SenhaHash, administrador.Salt), AdministradoresMensagens.administradorEncontrado);
                }
            }
            catch(Exception erro)
            {
                await _log.Log(erro);

                resposta = Resposta<AdministradoresPesquisarDto>.FalhaCatch();
            }

            return resposta;
        }

        public async Task<Resposta<List<AdministradoresPesquisarDto>>> RegistrarAdministrador(AdministradoresRegistrarDto administrador)
        {
            Resposta<List<AdministradoresPesquisarDto>> resposta;

            try
            {
                AdministradoresModel? administradorVerificar = await _livros.Administradores.FirstOrDefaultAsync(a => a.Email == administrador.Email);

                if (administradorVerificar != null)
                {
                    resposta = Resposta<List<AdministradoresPesquisarDto>>.Falha(AdministradoresMensagens.administradorRepetido);
                }
                else
                {
                    SenhaDto senha = CriptografiaHelper.GerarSenhaHash(administrador.Senha);

                    await _livros.Administradores.AddAsync(new AdministradoresModel(administrador.Nome, administrador.Email, senha.Senha, senha.Salt));

                    await _livros.SaveChangesAsync();

                    List<AdministradoresPesquisarDto> administradores = await ListarAdministradores();

                    resposta = Resposta<List<AdministradoresPesquisarDto>>.Sucesso(administradores, AdministradoresMensagens.administradorRegistrado);
                }
            }
            catch(Exception erro)
            {
                await _log.Log(erro);

                resposta = Resposta<List<AdministradoresPesquisarDto>>.FalhaCatch();
            }

            return resposta;
        }

        public async Task<Resposta<List<AdministradoresPesquisarDto>>> AtualizarAdministrador(AdministradoresAlterarDto administrador)
        {
            Resposta<List<AdministradoresPesquisarDto>> resposta;

            try
            {
                AdministradoresModel? administradorAtualizar = await _livros.Administradores.FirstOrDefaultAsync(a => a.Id == administrador.Id);

                if (administradorAtualizar == null)
                {
                    resposta = Resposta<List<AdministradoresPesquisarDto>>.FalhaPesquisa(AdministradoresMensagens.administradorInexistente);
                }
                else
                {
                    AdministradoresModel? administradorVerificar = await _livros.Administradores.FirstOrDefaultAsync(a => a.Email == administrador.Email && a.Id != administrador.Id);

                    if (administradorVerificar != null)
                    {
                        resposta = Resposta<List<AdministradoresPesquisarDto>>.Falha(AdministradoresMensagens.administradorRepetido);
                    }
                    else
                    {
                        SenhaDto senha = CriptografiaHelper.GerarSenhaHash(administrador.Senha);

                        administradorAtualizar.Nome = administrador.Nome;
                        administradorAtualizar.Email = administrador.Email;
                        administradorAtualizar.SenhaHash = senha.Senha;
                        administradorAtualizar.Salt = senha.Salt;

                        await _livros.SaveChangesAsync();

                        List<AdministradoresPesquisarDto> administradores = await ListarAdministradores();

                        resposta = Resposta<List<AdministradoresPesquisarDto>>.Sucesso(administradores, AdministradoresMensagens.administradorAtualizado);
                    }
                }                 
            }
            catch(Exception erro)
            {
                await _log.Log(erro);

                resposta = Resposta<List<AdministradoresPesquisarDto>>.FalhaCatch();
            }

            return resposta;
        }

        public async Task<Resposta<List<AdministradoresPesquisarDto>>> RemoverAdministrador(int id)
        {
            Resposta<List<AdministradoresPesquisarDto>> resposta;

            try
            {
                AdministradoresModel? admistradorRemover = await _livros.Administradores.FirstOrDefaultAsync(a => a.Id == id);

                if (admistradorRemover == null)
                {
                    resposta = Resposta<List<AdministradoresPesquisarDto>>.FalhaPesquisa(AdministradoresMensagens.administradorInexistente);
                }
                else
                {
                    _livros.Administradores.Remove(admistradorRemover);

                    await _livros.SaveChangesAsync();

                    List<AdministradoresPesquisarDto> administradores = await ListarAdministradores();

                    resposta = Resposta<List<AdministradoresPesquisarDto>>.Sucesso(administradores, AdministradoresMensagens.administradorRemovido);
                }
            }
            catch(Exception erro)
            {
                await _log.Log(erro);

                resposta = Resposta<List<AdministradoresPesquisarDto>>.FalhaCatch();
            }

            return resposta;
        }
    }
}
