using livros_api.Banco_de_dados;
using livros_api.Dtos.Administradores;
using livros_api.Helpers;
using livros_api.Mensagens;
using livros_api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using livros_api.Servicos.Interfaces;

namespace livros_api.Servicos
{
    public class LoginServico: ILogin
    {
        private readonly LivrosContext _livros;
        private readonly ILogs _log;
        private readonly IConfiguration _config;

        public LoginServico(LivrosContext livros, ILogs log, IConfiguration config)
        {
            _livros = livros;
            _log = log;
            _config = config;
        }

        public async Task<Resposta<string>> AdministradorLogin(LoginDto login)
        {
            Resposta<string> resposta;

            try
            {
                AdministradoresModel? administrador = await _livros.Administradores.FirstOrDefaultAsync(a => a.Email == login.Email);

                if (administrador == null)
                {
                    resposta = Resposta<string>.FalhaPesquisa(AdministradoresMensagens.AutenticacaoInvalida);
                }
                else
                {
                    SenhaDto senha = CriptografiaHelper.Verificacao(login.Senha, administrador.Salt);

                    if (administrador.SenhaHash != senha.Senha)
                    {
                        resposta = Resposta<string>.FalhaPesquisa(AdministradoresMensagens.AutenticacaoInvalida);
                    }
                    else
                    {
                        List<Claim> claims = new List<Claim>()
                        {
                            new Claim("Nome", administrador.Nome),
                            new Claim("E-Mail", administrador.Email)
                        };

                        SymmetricSecurityKey chave = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config.GetSection("AppSettings:Token").Value!));

                        SigningCredentials credencial = new SigningCredentials(chave, SecurityAlgorithms.HmacSha512);

                        JwtSecurityToken jwt = new JwtSecurityToken(claims: claims, expires: DateTime.Now.AddHours(1), signingCredentials: credencial);

                        string token = new JwtSecurityTokenHandler().WriteToken(jwt);

                        resposta = Resposta<string>.Sucesso(token, AdministradoresMensagens.Autenticacao);
                    }
                }
            }
            catch(Exception erro)
            {
                await _log.Log(erro);

                resposta = Resposta<string>.FalhaCatch();
            }

            return resposta;
        }
    }
}
