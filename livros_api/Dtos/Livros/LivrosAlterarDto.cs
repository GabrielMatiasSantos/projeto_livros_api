using livros_api.Enumeradores;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;

namespace livros_api.Dtos.Livros
{
    public class LivrosAlterarDto
    {
        public required int Id { get; set; }

        [Required(ErrorMessage = "Informe o título do livro")]
        public required string Nome { get; set; }

        [Required(ErrorMessage = "Informe o autor do livro")]
        public int AutorFk { get; set; }

        [Required(ErrorMessage = "Informe a data de publicação do livro")]
        public DateOnly DataPublicacao { get; set; }

        [Required(ErrorMessage = "Informe a editora do livro")]
        public int EditoraFk { get; set; }

        [Required(ErrorMessage = "Informe a categoria do livro")]
        public Categorias Categoria { get; set; }

        [Required(ErrorMessage = "Informe o idioma do livro")]
        public Idiomas Idioma { get; set; }

        [Required(ErrorMessage = "Informe uma descrição do livro")]
        public required string Descricao { get; set; }


        [SetsRequiredMembers]
        public LivrosAlterarDto(int id, string nome, int autorFk, DateOnly dataPublicacao, int editoraFk, Categorias categoria, Idiomas idioma, string descricao)
        {
            this.Id = id;
            this.Nome = nome;
            this.AutorFk = autorFk;
            this.DataPublicacao = dataPublicacao;
            this.EditoraFk = editoraFk;
            this.Categoria = categoria;
            this.Idioma = idioma;
            this.Descricao = descricao;
        }
    }
}
