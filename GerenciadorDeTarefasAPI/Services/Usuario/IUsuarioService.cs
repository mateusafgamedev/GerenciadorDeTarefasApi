using GerenciadorDeTarefasAPI.Common;
using GerenciadorDeTarefasAPI.Dtos.UsuarioDto;

namespace GerenciadorDeTarefasAPI.Services.Usuario
{
    public interface IUsuarioService
    {

        Task<Resultado> CadastrarUsuario(CadastrarUsuarioDto usuarioDto);

        Task<Resultado<List<ListarUsuariosDto>>> ListarUsuarios();

        Task<Resultado<ListarUsuariosDto>> BuscarUsuarioPorId(Guid usuarioId);

        Task<Resultado> DeletarUsuario(Guid usuarioId);

        Task<Resultado> EditarDadosUsuario(Guid usuarioId, EditarDadosUsuarioDto editarDadosUsuarioDto);
    }
}
