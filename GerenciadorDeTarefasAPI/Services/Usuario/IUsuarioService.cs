using GerenciadorDeTarefasAPI.Common;
using GerenciadorDeTarefasAPI.Dtos.UsuarioDto;

namespace GerenciadorDeTarefasAPI.Services.Usuario
{
    public interface IUsuarioService
    {

        Task<Resultado> CadastrarUsuario(CadastrarUsuarioDto usuarioDto);

        Task<Resultado<List<ListarUsuariosDto>>> ListarUsuarios();

        Task<Resultado<ListarUsuariosDto>> BuscarUsuarioPorUsername(string username);

        Task<Resultado> DeletarUsuario(string username);

        Task<Resultado> EditarDadosUsuario(string username, EditarDadosUsuarioDto editarDadosUsuarioDto);
    }
}
