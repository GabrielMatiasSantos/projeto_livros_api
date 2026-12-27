using livros_api.Enumeradores;

namespace livros_api.Dtos.Livros
{
    public class LivrosPesquisarDto
    {
        public int Id { get; set; }

        public string? Nome { get; set; }

        public int AutorFk { get; set; }

        public DateOnly DataPublicacao { get; set; }

        public int EditoraFk { get; set; }

        public Categorias Categoria { get; set; }

        public Idiomas Idioma { get; set; }

        public string? Descricao { get; set; }

        
        public LivrosPesquisarDto(int id, string nome, int autorFk, DateOnly dataPublicacao, int editoraFk, Categorias categoria, Idiomas idioma, string descricao)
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
