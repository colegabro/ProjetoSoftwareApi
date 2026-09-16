using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TaskFlowApi.Entities
{
    [Table("tarefas"), PrimaryKey(nameof(Id))]
    public class Tarefa
    {
        [Column("id_tarefa")]
        public int Id { get; set; }

        [Column("titulo")]
        public string Titulo { get; set; } = string.Empty;

        [Column("descricao")]
        public string? Descricao { get; set; }

        [Column("status")]
        public string Status { get; set; } = "A Fazer";

        [Column("prioridade")]
        public string Prioridade { get; set; } = "Media";

        [Column("data_vencimento")]
        public DateOnly? DataVencimento { get; set; }

        [Column("id_projeto")]
        public int IdProjeto { get; set; }

        [Column("id_usuario_responsavel")]
        public int? IdUsuarioResponsavel { get; set; }
    }
}
