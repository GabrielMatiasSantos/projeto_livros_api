using livros_api.Dtos.Administradores;

namespace livros_api.Servicos.Interfaces
{
    public interface ILogin
    {
        Task<Resposta<string>> AdministradorLogin(LoginDto login);
    }
}
