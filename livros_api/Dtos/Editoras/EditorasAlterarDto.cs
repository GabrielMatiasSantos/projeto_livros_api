using System.ComponentModel.DataAnnotations;

namespace livros_api.Dtos.Editoras
{
    public class EditorasAlterarDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Informe o nome da editora.")]
        public required string Nome { get; set; }
    }
}
