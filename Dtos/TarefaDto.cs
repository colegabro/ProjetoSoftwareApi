using System.ComponentModel.DataAnnotations;

namespace TaskFlowApi.Dtos
{
    public class TarefaDto
    {
        [Required(ErrorMessage = "O campo 'titulo' é obrigatório")]
        [MinLength(3, ErrorMessage = "Obrigatório mínimo de 3 caracteres")]
        public required string Titulo { get; set; }

        public string? Descricao { get; set; }

        public string? Prioridade { get; set; }

        public DateOnly? DataVencimento { get; set; }

        [Required(ErrorMessage = "O campo 'idProjeto' é obrigatório")]
        public int IdProjeto { get; set; }

        public int? IdUsuarioResponsavel { get; set; }
    }

    public class TarefaUpdateDto : TarefaDto
    {
        public string? Status { get; set; }
    }
}
