using livros_api.Dtos.Autores;

namespace livros_api.Servicos.Interfaces
{
    public interface IAutores
    {
        Task<Resposta<List<AutoresPesquisarDto>>> PesquisarAutores();

        Task<Resposta<AutoresPesquisarDto>> PesquisarAutor(int id);

        Task<Resposta<List<AutoresPesquisarDto>>> RegistrarAutor(AutoresRegistrarDto autor);

        Task<Resposta<List<AutoresPesquisarDto>>> AtualizarAutor(AutoresAlterarDto autor);

        Task<Resposta<List<AutoresPesquisarDto>>> RemoverAutor(int id);
    }
}
