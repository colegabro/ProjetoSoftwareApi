using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TaskFlowApi.Entities
{
    [Table("projetos"), PrimaryKey(nameof(Id))]
    public class Projeto
    {
        [Column("id_projeto")]
        public int Id { get; set; }

        [Column("nome")]
        public string Nome { get; set; } = string.Empty;

        [Column("descricao")]
        public string? Descricao { get; set; }

        [Column("data_inicio")]
        public DateOnly DataInicio { get; set; }

        [Column("data_termino")]
        public DateOnly? DataTermino { get; set; }

        [Column("status")]
        public string Status { get; set; } = "Planejado";

        [Column("id_usuario_criador")]
        public int IdUsuarioCriador { get; set; }
    }
}
