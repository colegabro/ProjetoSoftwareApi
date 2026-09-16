using System.ComponentModel.DataAnnotations;

namespace TaskFlowApi.Dtos
{
    public class ProjetoUsuarioDto
    {
        [Required(ErrorMessage = "O campo 'idUsuario' é obrigatório")]
        public int IdUsuario { get; set; }

        public string? PapelNoProjeto { get; set; }
    }
}
