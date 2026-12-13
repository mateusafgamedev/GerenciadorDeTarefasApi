using Microsoft.AspNetCore.Identity;

namespace GerenciadorDeTarefasAPI.Entity
{
    public class UsuarioEntity : IdentityUser<Guid>
    {
        public string Nome { get; set; } = string.Empty;
        public string Sobrenome { get; set; } = string.Empty;
        public TimeOnly? PeriodoDeAtividadeInicio { get; set; }
        public TimeOnly? PeriodoDeAtividadeFim { get; set; }
        public bool ContaAtiva { get; set; } = true;
        public DateOnly DataDeCadastro { get; set; } = DateOnly.FromDateTime(
            TimeZoneInfo.ConvertTimeFromUtc(
                DateTime.UtcNow,
                TimeZoneInfo.FindSystemTimeZoneById("America/Sao_Paulo")));
        public List<AtividadeEntity> Atividades { get; set; } = new();

    }
}
