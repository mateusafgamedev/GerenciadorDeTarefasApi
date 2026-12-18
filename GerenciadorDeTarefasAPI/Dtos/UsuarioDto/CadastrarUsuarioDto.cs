using System.ComponentModel.DataAnnotations;

namespace GerenciadorDeTarefasAPI.Dtos.UsuarioDto
{
    public class CadastrarUsuarioDto
    {
        [Required(ErrorMessage = "O Nome é obrigatório"), MaxLength(100, ErrorMessage = "O Nome não pode exceder 100 caracteres")]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "O Sobrenome é obrigatório"), MaxLength(100, ErrorMessage = "O Sobrenome não pode exceder 100 caracteres")]
        public string Sobrenome { get; set; } = string.Empty;

        [Required(ErrorMessage = "O Nome de Usuário é obrigatório"),
            MaxLength(100, ErrorMessage = "O Nome de Usuário não pode exceder 100 caracteres")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "O E-mail é obrigatório"), 
            RegularExpression(@"^[^@\s]+@[^@\s]+\.[^@\s]{2,}$", ErrorMessage = "Formato de E-mail inválido"),
            MaxLength(100, ErrorMessage = "O Email não pode exceder 100 caracteres")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "A Confirmação do E-mail é obrigatória"), 
            Compare(nameof(Email), ErrorMessage = "Os e-mails não correspondem.")]
        public string ConfirmarEmail { get; set; } = string.Empty;

        [Required(ErrorMessage = "A Senha é obrigatória")]
        public string Senha { get; set; } = string.Empty;

        [Required(ErrorMessage = "A Confirmação da Senha é obrigatória"), 
            Compare(nameof(Senha), ErrorMessage = "As senhas não correspondem.")]
        public string ConfirmarSenha { get; set; } = string.Empty;
        public TimeOnly? PeriodoDeAtividadeInicio { get; set; }
        public TimeOnly? PeriodoDeAtividadeFim { get; set; }
    }
}
