using GerenciadorDeTarefasAPI.Common;
using GerenciadorDeTarefasAPI.Dtos.Respostas;
using GerenciadorDeTarefasAPI.Dtos.UsuarioDto;

namespace GerenciadorDeTarefasAPI.Services.Usuario
{
    public interface IUsuarioService
    {

        Task<ApiResponse<string>> CadastrarUsuario(CadatrarUsuarioDto usuarioDto);

        Task<ApiResponse<List<ListarUsuariosDto>>> ListarUsuarios();

        Task<ApiResponse<ListarUsuariosDto>> BuscarUsuarioPorUsername(string username);

        Task<Resultado> DeletarUsuario(string username);

        Task<ApiResponse<string>> EditarDadosUsuario(string usuarioId, EditarDadosUsuarioDto editarDadosUsuarioDto);
    }
}
