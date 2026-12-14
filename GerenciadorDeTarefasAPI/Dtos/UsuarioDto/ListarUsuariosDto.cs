namespace GerenciadorDeTarefasAPI.Dtos.UsuarioDto
{
    public class ListarUsuariosDto
    {
    
            public Guid Id { get; set; }
            public string Nome { get; set; } = string.Empty;
        public string Sobrenome { get; set; } = string.Empty;
            public string Role { get; set; } = string.Empty;
        public TimeOnly? PeriodoDeAtividadeInicio { get; set; }
            public TimeOnly? PeriodoDeAtividadeFim { get; set; }
            public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateOnly DataDeCadastro { get; set; } = DateOnly.FromDateTime(
                TimeZoneInfo.ConvertTimeFromUtc(
                    DateTime.UtcNow,
                    TimeZoneInfo.FindSystemTimeZoneById("America/Sao_Paulo")));

    }
}
