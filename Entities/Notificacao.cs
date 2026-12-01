using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TaskFlowApi.Entities
{
    [Table("notificacoes"), PrimaryKey(nameof(Id))]
    public class Notificacao
    {
        [Column("id_notificacao")]
        public int Id { get; set; }

        [Column("id_usuario_destino")]
        public int IdUsuarioDestino { get; set; }

        [Column("id_comentario")]
        public int IdComentario { get; set; }

        [Column("mensagem")]
        public string Mensagem { get; set; } = string.Empty;

        [Column("lida")]
        public bool Lida { get; set; } = false;

        [Column("data_hora")]
        public DateTime DataHora { get; set; } = DateTime.Now;
    }
}
