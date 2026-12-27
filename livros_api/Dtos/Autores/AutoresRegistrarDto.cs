using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;

namespace livros_api.Dtos.Autores
{
    public class AutoresRegistrarDto
    {
        [Required(ErrorMessage = "Informe o nome do autor")]
        public required string Nome { get; set; }


        [SetsRequiredMembers]
        public AutoresRegistrarDto(string nome)
        {
            Nome = nome;
        }
    }
}
