using System.ComponentModel.DataAnnotations;

namespace ApiFilmes.Models
{
    public class Filme
    {

        [Key]
        [Required]
        public int Id { get; set; }
        [Required(ErrorMessage = "O título do filme é obrigatório")]
        public string Titulo { get; set; } = string.Empty;

        [Required(ErrorMessage = "O gênero do filme é obrigatório")]
        public string Genero { get; set; } = string.Empty;
        [Required]
        [Range(70,600, ErrorMessage = "A duração deve ter entre 70 e 600 minutos")]
        public int Duracao { get; set; }
    }
}
