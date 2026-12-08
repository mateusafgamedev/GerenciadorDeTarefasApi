using GerenciadorDeTarefasAPI.Data;
using GerenciadorDeTarefasAPI.Entity;
using System.ComponentModel.DataAnnotations;

namespace GerenciadorDeTarefasAPI.Dtos.UsuarioDto
{
    public class CadatrarUsuarioDto
    {
        [Required]
        public string Nome { get; set; } = string.Empty;
        [Required]
        public string Sobrenome { get; set; } = string.Empty;
        [Required]
        public string Username { get; set; } = string.Empty;
        [Required(ErrorMessage = "E-mails já cadastrado"), EmailAddress]
        public string Email { get; set; } = string.Empty;
        [Required, EmailAddress, Compare(nameof(Email), ErrorMessage = "Os e-mails não correspondem.")]
        public string ConfirmarEmail { get; set; } = string.Empty;
        [Required]
        public string Senha { get; set; } = string.Empty;
        [Required, Compare(nameof(Senha), ErrorMessage = "As senhas não correspondem.")]
        public string ConfirmarSenha { get; set; } = string.Empty;
        [Required]
        public int Idade { get; set; } 
        public TimeOnly? PeriodoDeAtividadeInicio { get; set; }
        public TimeOnly? PeriodoDeAtividadeFim { get; set; }
        public DateTime DataDeCadastro { get; set; } = DateTime.Now;
    }
}
