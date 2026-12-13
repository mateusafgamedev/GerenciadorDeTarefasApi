using System.ComponentModel.DataAnnotations;

namespace GerenciadorDeTarefasAPI.Dtos.UsuarioDto
{
    public class EditarDadosUsuarioDto
    {
        public string? Nome { get; set; }
        public string? Sobrenome { get; set; } 
        public string? Username { get; set; }

        [EmailAddress(ErrorMessage = "O e-mail informado não é válido.")]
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
