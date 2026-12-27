using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;

namespace livros_api.Dtos.Administradores
{
    public class SenhaDto
    {
        public required string Senha { get; set; }

        public required byte[] Salt { get; set; }


        [SetsRequiredMembers]
        public SenhaDto(string senha)
        {
            this.Senha = senha;
        }


        [SetsRequiredMembers]
        public SenhaDto(string senha, byte[] salt)
        {
            this.Senha = senha;
            this.Salt = salt;
        }
    }
}
