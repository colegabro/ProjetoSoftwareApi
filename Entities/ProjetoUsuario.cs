using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TaskFlowApi.Entities
{
    [Table("projetos_usuarios"), PrimaryKey(nameof(IdProjeto), nameof(IdUsuario))]
    public class ProjetoUsuario
    {
        [Column("id_projeto")]
        public int IdProjeto { get; set; }

        [Column("id_usuario")]
        public int IdUsuario { get; set; }

        [Column("papel_no_projeto")]
        public string PapelNoProjeto { get; set; } = "Membro";
    }
}
