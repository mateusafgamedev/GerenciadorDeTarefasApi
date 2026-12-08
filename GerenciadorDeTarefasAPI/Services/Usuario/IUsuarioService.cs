using GerenciadorDeTarefasAPI.Dtos.UsuarioDto;
using GerenciadorDeTarefasAPI.Entity;

namespace GerenciadorDeTarefasAPI.Services.Usuario
{
    public interface IUsuarioService
    {

        Task<ResponseEntity<string>> CadastrarUsuario(CadatrarUsuarioDto usuarioDto);
    }
}
