using System.ComponentModel.DataAnnotations;

namespace livros_api.Models
{
    public class EditorasModel
    {
        [Key]
        public int Id { get; set; }

        public string? Nome { get; set; }

        public List<LivrosModel>? Livros { get; set; }


        public EditorasModel(string nome)
        {
            this.Nome = nome;
        }

        public EditorasModel(int id, string nome)
        {
            this.Id = id;
            this.Nome = nome;
        }
    }
}
