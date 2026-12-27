using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using System.ComponentModel.DataAnnotations;

namespace livros_api.Models
{
    public class AdministradoresModel
    {
        [Key]
        public int Id { get; set; }

        public string Nome { get; set; }

        public string Email { get; set; }

        public string SenhaHash { get; set; }

        public byte[] Salt { get; set; }


        public AdministradoresModel(string nome, string email, string senhaHash, byte[] salt)
        {
            this.Nome = nome;
            this.Email = email;
            this.SenhaHash = senhaHash;
            this.Salt = salt;
        }
    }
}
