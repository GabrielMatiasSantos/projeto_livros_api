using System.ComponentModel.DataAnnotations;

namespace livros_api.Models
{
    public class AutoresModel
    {
        [Key]
        public int Id { get; set; }

        public string? Nome { get; set; }

        public List<LivrosModel>? Livros { get; set; }


        public AutoresModel(string nome)
        {
            this.Nome = nome;
        }

        public AutoresModel(int id, string nome)
        {
            this.Id = id;
            this.Nome = nome;
        }
    }
}
