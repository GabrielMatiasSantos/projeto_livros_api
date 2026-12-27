using System.ComponentModel.DataAnnotations;

namespace livros_api.Dtos.Autores
{
    public class AutoresAlterarDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Informe o nome do autor")]
        public required string Nome { get; set; }

        
        public AutoresAlterarDto(int id, string nome)
        {
            Id = id;
            Nome = nome;
        }
    }
}
