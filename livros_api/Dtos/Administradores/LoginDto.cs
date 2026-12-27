using System.Diagnostics.CodeAnalysis;

namespace livros_api.Dtos.Administradores
{
    public class LoginDto
    {
        public required string Email { get; set; }

        public required string Senha { get; set; }



        [SetsRequiredMembers]
        public LoginDto(string email, string senha)
        {
            this.Email = email;
            this.Senha = senha;
        }
    }
}
