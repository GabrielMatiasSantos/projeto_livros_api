namespace livros_api.Dtos.Editoras
{
    public class EditorasPesquisarDto
    {
        public int? Id { get; set; }

        public string? Nome { get; set; }


        public EditorasPesquisarDto(int? id, string? nome)
        {
            Id = id;
            Nome = nome;
        }
    }
}
