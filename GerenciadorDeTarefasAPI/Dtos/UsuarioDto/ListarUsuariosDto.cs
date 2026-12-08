namespace GerenciadorDeTarefasAPI.Dtos.UsuarioDto
{
    public class ListarUsuariosDto
    {
    
            public Guid Id { get; set; }
            public string Nome { get; set; }
            public string Sobrenome { get; set; }
            public string Role { get; set; }
            public int Idade { get; set; }
            public TimeOnly? PeriodoDeAtividadeInicio { get; set; }
            public TimeOnly? PeriodoDeAtividadeFim { get; set; }
            public string UserName { get; set; }
            public string Email { get; set; }
            public DateTime DataDeCadastro { get; set; }
        
    }
}
