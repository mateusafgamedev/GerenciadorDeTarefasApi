using System.ComponentModel.DataAnnotations;

namespace GerenciadorDeTarefasAPI.Dtos.UsuarioDto
{
    public class EditarDadosUsuarioDto
    {
        [MaxLength(100, ErrorMessage = "O Nome não pode exceder 100 caracteres")]
        public string? Nome { get; set; }
        [MaxLength(100, ErrorMessage = "O Sobrenome não pode exceder 100 caracteres")]
        public string? Sobrenome { get; set; } 
        public string? Username { get; set; }

        [RegularExpression(@"^[^@\s]+@[^@\s]+\.[^@\s]{2,}$", ErrorMessage = "Formato de E-mail inválido")]
        public string? Email { get; set; } 
        [Compare(nameof(Email), ErrorMessage = "Os e-mails não correspondem.")]
        public string? ConfirmarEmail { get; set; }

        public string? SenhaAtual { get; set; }
        public string? NovaSenha { get; set; }
        [Compare(nameof(NovaSenha), ErrorMessage = "As senhas não correspondem.")]
        public string? ConfirmarNovaSenha { get; set; }
        public TimeOnly? PeriodoDeAtividadeInicio { get; set; }
        public TimeOnly? PeriodoDeAtividadeFim { get; set; }

        public bool TemAlteracao() => 
            new[] { Nome, Sobrenome, Username, Email, NovaSenha }
            .Any(v => !string.IsNullOrWhiteSpace(v))
            || PeriodoDeAtividadeInicio.HasValue
            || PeriodoDeAtividadeFim.HasValue;
    }

    
        
}
