using System.ComponentModel.DataAnnotations;

namespace TaskFlowApi.Dtos
{
    public class ProjetoDto
    {
        [Required(ErrorMessage = "O campo 'nome' é obrigatório")]
        [MinLength(3, ErrorMessage = "Obrigatório mínimo de 3 caracteres")]
        public required string Nome { get; set; }

        public string? Descricao { get; set; }

        [Required(ErrorMessage = "O campo 'dataInicio' é obrigatório")]
        public DateOnly DataInicio { get; set; }

        public DateOnly? DataTermino { get; set; }

        [Required(ErrorMessage = "O campo 'idUsuarioCriador' é obrigatório")]
        public int IdUsuarioCriador { get; set; }
    }

    public class ProjetoUpdateDto : ProjetoDto
    {
        public string? Status { get; set; }
    }
}
