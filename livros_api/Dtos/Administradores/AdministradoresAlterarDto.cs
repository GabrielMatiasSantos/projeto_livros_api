using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;

namespace livros_api.Dtos.Administradores
{
    public class AdministradoresAlterarDto
    {
        public required int Id { get; set; }

        [Required(ErrorMessage = "Informe o nome do administrador")]
        public required string Nome { get; set; }

        [Required(ErrorMessage = "Informe o e-mail do administrador")]
        [EmailAddress]
        public required string Email { get; set; }

        [Required(ErrorMessage = "Informe a senha do administrador")]
        [MinLength(8, ErrorMessage = "A senha deve conter no mínimo 8 caracteres")]
        public required string Senha { get; set; }

        [Required(ErrorMessage = "Confirme a senha do administrador")]
        [Compare("Senha", ErrorMessage = "Falha na confirmação da senha")]
        public required string ConfirmarSenha { get; set; }



        [SetsRequiredMembers]
        public AdministradoresAlterarDto(int id, string nome, string email, string senha, string confirmarSenha)
        {
            this.Id = id;
            Nome = nome;
            Email = email;
            Senha = senha;
            ConfirmarSenha = confirmarSenha;
        }
    }
}
