using GerenciadorDeTarefasAPI.Dtos.UsuarioDto;
using GerenciadorDeTarefasAPI.Entity;

namespace GerenciadorDeTarefasAPI.Services.Usuario
{
    public interface IUsuarioService
    {

        Task<ResponseEntity<string>> CadastrarUsuario(CadatrarUsuarioDto usuarioDto);

        Task<ResponseEntity<List<ListarUsuariosDto>>> ListarUsuarios();

        Task<ResponseEntity<ListarUsuariosDto>> BuscarUsuarioPorUsername(string username);

        Task<ResponseEntity<string>> DeletarUsuario(string username);

        Task<ResponseEntity<string>> EditarDadosUsuario(string usuarioId, EditarDadosUsuarioDto editarDadosUsuarioDto);
    }
}
