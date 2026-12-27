namespace livros_api.Dtos.Administradores
{
    public class AdministradoresPesquisarDto
    {
        public int Id { get; set; }

        public string Nome { get; set; }

        public string Email { get; set; }

        public string SenhaHash { get; set; }

        public byte[] Salt { get; set; }

        
        public AdministradoresPesquisarDto(int id, string nome, string email, string senhaHash, byte[] salt)
        {
            Id = id;
            Nome = nome;
            Email = email;
            SenhaHash = senhaHash;
            Salt = salt;
        }
    }
}
