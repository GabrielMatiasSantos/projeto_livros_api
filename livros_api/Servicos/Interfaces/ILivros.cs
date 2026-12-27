using livros_api.Dtos;
using livros_api.Dtos.Livros;

namespace livros_api.Servicos.Interfaces
{
    public interface ILivros
    {
        Task<Resposta<List<LivrosPesquisarDto>>> PesquisarLivros();

        Task<Resposta<List<LivrosPesquisarDto>>> PesquisarLivrosAutor(int autor);

        Task<Resposta<List<LivrosPesquisarDto>>> PesquisarLivroEdicoes(int autor, string livro);

        Task<Resposta<LivrosPesquisarDto>> PesquisarLivro(int id);

        Task<Resposta<List<LivrosPesquisarDto>>> RegistrarLivro(LivrosRegistrarDto livro);

        Task<Resposta<List<LivrosPesquisarDto>>> AtualizarLivro(LivrosAlterarDto livro);

        Task<Resposta<List<LivrosPesquisarDto>>> RemoverLivro(int id);
    }
}
