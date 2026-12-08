using GerenciadorDeTarefasAPI.Data;
using GerenciadorDeTarefasAPI.Entity;
using System.ComponentModel.DataAnnotations;

namespace GerenciadorDeTarefasAPI.Dtos.UsuarioDto
{
    public class CadatrarUsuarioDto
    {
        [Required(ErrorMessage = "O Nome é obrigatório")]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "O Sobrenome é obrigatório")]
        public string Sobrenome { get; set; } = string.Empty;

        [Required(ErrorMessage = "O Nome de Usuário é obrigatório")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "O E-mail é obrigatório"), 
            EmailAddress(ErrorMessage = "O E-mail não é válido")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "A Confirmação do E-mail é obrigatória"), 
            Compare(nameof(Email), ErrorMessage = "Os e-mails não correspondem.")]
        public string ConfirmarEmail { get; set; } = string.Empty;

        [Required(ErrorMessage = "A Senha é obrigatória")]
        public string Senha { get; set; } = string.Empty;

        [Required(ErrorMessage = "A Confirmação da Senha é obrigatória"), 
            Compare(nameof(Senha), ErrorMessage = "As senhas não correspondem.")]
        public string ConfirmarSenha { get; set; } = string.Empty;

        [Range(1, 100, ErrorMessage = "A Idade é obrigatória")]
        public int Idade { get; set; } 

        public TimeOnly? PeriodoDeAtividadeInicio { get; set; }
        public TimeOnly? PeriodoDeAtividadeFim { get; set; }
        public DateTime DataDeCadastro { get; set; } = DateTime.Now;
    }
}
