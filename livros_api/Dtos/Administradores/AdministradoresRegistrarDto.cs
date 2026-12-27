using Microsoft.OpenApi.MicrosoftExtensions;
using System.ComponentModel.DataAnnotations;

namespace livros_api.Dtos.Administradores
{
    public class AdministradoresRegistrarDto
    {
        [Required(ErrorMessage = "Informe o nome do administrador")]
        public string Nome { get; set; }

        [Required(ErrorMessage = "Informe o e-mail do administrador")]
        [EmailAddress]
        public string Email { get; set; }

        [Required(ErrorMessage = "Informe a senha do administrador")]
        [MinLength(8, ErrorMessage = "A senha deve conter no mínimo 8 caracteres")]
        public string Senha { get; set; }

        [Required(ErrorMessage = "Confirme a senha do administrador")]
        [Compare("Senha", ErrorMessage = "Falha na confirmação da senha")]
        public string ConfirmarSenha { get; set; }

        
        public AdministradoresRegistrarDto(string nome, string email, string senha, string confirmarSenha)
        {
            Nome = nome;
            Email = email;
            Senha = senha;
            ConfirmarSenha = confirmarSenha;
        }
    }
}
