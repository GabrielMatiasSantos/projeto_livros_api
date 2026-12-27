using livros_api.Dtos.Editoras;

namespace livros_api.Servicos.Interfaces
{
    public interface IEditoras
    {
        Task<Resposta<List<EditorasPesquisarDto>>> PesquisarEditoras();

        Task<Resposta<EditorasPesquisarDto>> PesquisarEditora(int id);

        Task<Resposta<List<EditorasPesquisarDto>>> RegistrarEditora(EditorasRegistrarDto editora);

        Task<Resposta<List<EditorasPesquisarDto>>> AtualizarEditora(EditorasAlterarDto editora);

        Task<Resposta<List<EditorasPesquisarDto>>> RemoverEditora(int id);
    }
}
