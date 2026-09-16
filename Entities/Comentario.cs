using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TaskFlowApi.Entities
{
    [Table("comentarios"), PrimaryKey(nameof(Id))]
    public class Comentario
    {
        [Column("id_comentario")]
        public int Id { get; set; }

        [Column("texto")]
        public string Texto { get; set; } = string.Empty;

        [Column("data_hora")]
        public DateTime DataHora { get; set; } = DateTime.Now;

        [Column("id_tarefa")]
        public int IdTarefa { get; set; }

        [Column("id_usuario_autor")]
        public int IdUsuarioAutor { get; set; }
    }
}
