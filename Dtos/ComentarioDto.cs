using System.ComponentModel.DataAnnotations;

namespace TaskFlowApi.Dtos
{
    public class ComentarioDto
    {
        [Required(ErrorMessage = "O campo 'texto' é obrigatório")]
        [MinLength(1, ErrorMessage = "O comentário não pode ser vazio")]
        public required string Texto { get; set; }

        [Required(ErrorMessage = "O campo 'idTarefa' é obrigatório")]
        public int IdTarefa { get; set; }

        [Required(ErrorMessage = "O campo 'idUsuarioAutor' é obrigatório")]
        public int IdUsuarioAutor { get; set; }
    }
}
