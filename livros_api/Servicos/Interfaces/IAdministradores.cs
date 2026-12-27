using livros_api.Dtos.Administradores;

namespace livros_api.Servicos.Interfaces
{
    public interface IAdministradores
    {
        Task<Resposta<List<AdministradoresPesquisarDto>>> PesquisarAdministradores();

        Task<Resposta<AdministradoresPesquisarDto>> PesquisarAdministrador(int id);

        Task<Resposta<List<AdministradoresPesquisarDto>>> RegistrarAdministrador(AdministradoresRegistrarDto administrador);

        Task<Resposta<List<AdministradoresPesquisarDto>>> AtualizarAdministrador(AdministradoresAlterarDto administrador);

        Task<Resposta<List<AdministradoresPesquisarDto>>> RemoverAdministrador(int id);
    }
}
