namespace livros_api.Dtos.Autores
{
    public class AutoresPesquisarDto
    {
        public int Id { get; set; }

        public string? Nome { get; set; }


        public AutoresPesquisarDto(int id, string? nome)
        {
            Id = id;
            Nome = nome;
        }
    }
}
