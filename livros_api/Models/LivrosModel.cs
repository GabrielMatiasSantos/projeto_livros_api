using livros_api.Enumeradores;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace livros_api.Models
{
    public class LivrosModel
    {
        [Key]
        public int Id { get; set; }

        public string Nome { get; set; }

        public AutoresModel Autor { get; set; }

        [ForeignKey("Autor")]
        public int AutorFk { get; set; }

        public DateOnly DataPublicacao { get; set; }

        public EditorasModel Editora { get; set; }

        [ForeignKey("Editora")]
        public int EditoraFk { get; set; }

        public Categorias Categoria { get; set; }

        public Idiomas Idioma { get; set; }

        public string Descricao { get; set; }


        public LivrosModel(string nome, int autorFk, DateOnly dataPublicacao, int editoraFk, Categorias categoria, Idiomas idioma, string descricao)
        {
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
