using System.ComponentModel.DataAnnotations;

namespace GerenciadorDeTarefasAPI.Dtos.UsuarioDto
{
    public class EditarDadosUsuarioDto
    {
        
        public string? Nome { get; set; } = string.Empty;
        public string? Sobrenome { get; set; } = string.Empty;
        public string? Username { get; set; } = string.Empty;
        public string? Email { get; set; } = string.Empty;
        [Compare(nameof(Email), ErrorMessage = "Os e-mails não correspondem.")]
        public string? ConfirmarEmail { get; set; } = string.Empty;
        public string? Senha { get; set; } = string.Empty;
        [Compare(nameof(Senha), ErrorMessage = "As senhas não correspondem.")]
        public string? ConfirmarSenha { get; set; } = string.Empty;
        public int? Idade { get; set; }
        public TimeOnly? PeriodoDeAtividadeInicio { get; set; }
        public TimeOnly? PeriodoDeAtividadeFim { get; set; }
    }
}
