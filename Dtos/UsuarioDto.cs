using System.ComponentModel.DataAnnotations;
using TaskFlowApi.Entities;

namespace TaskFlowApi.Dtos
{
    public class UsuarioCadastroDto
    {
        [Required(ErrorMessage = "O campo 'nomeCompleto' é obrigatório")]
        public required string NomeCompleto { get; set; }

        [Required(ErrorMessage = "O campo 'email' é obrigatório")]
        [EmailAddress(ErrorMessage = "Email inválido")]
        public required string Email { get; set; }

        [Required(ErrorMessage = "O campo 'senha' é obrigatório")]
        [MinLength(6, ErrorMessage = "A senha deve ter no mínimo 6 caracteres")]
        public required string Senha { get; set; }

        [Required(ErrorMessage = "O campo 'confirmacaoSenha' é obrigatório")]
        public required string ConfirmacaoSenha { get; set; }
    }

    public class UsuarioLoginDto
    {
        [Required]
        [EmailAddress]
        public required string Email { get; set; }

        [Required]
        public required string Senha { get; set; }
    }

    // Resposta pública de usuário: nunca expõe a senha (nem o hash).
    public class UsuarioResponseDto
    {
        public int Id { get; set; }
        public string NomeCompleto { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateTime DataCadastro { get; set; }

        public static UsuarioResponseDto De(Usuario usuario)
        {
            return new UsuarioResponseDto
            {
                Id = usuario.Id,
                NomeCompleto = usuario.NomeCompleto,
                Email = usuario.Email,
                DataCadastro = usuario.DataCadastro
            };
        }
    }
}
