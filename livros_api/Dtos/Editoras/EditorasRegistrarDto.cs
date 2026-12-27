using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;

namespace livros_api.Dtos.Editoras
{
    public class EditorasRegistrarDto
    {
        [Required(ErrorMessage = "Informe o nome da editora.")]
        public  required string Nome { get; set; }
    }
}
