using GerenciadorDeTarefasAPI.Common;
using GerenciadorDeTarefasAPI.Dtos.Respostas;
using GerenciadorDeTarefasAPI.Dtos.UsuarioDto;

namespace GerenciadorDeTarefasAPI.Services.Usuario
{
    public interface IUsuarioService
    {

        Task<Resultado> CadastrarUsuario(CadatrarUsuarioDto usuarioDto);

        Task<Resultado<List<ListarUsuariosDto>>> ListarUsuarios();

        Task<Resultado<ListarUsuariosDto>> BuscarUsuarioPorUsername(string username);

        Task<Resultado> DeletarUsuario(string username);

        Task<Resultado> EditarDadosUsuario(string usuarioId, EditarDadosUsuarioDto editarDadosUsuarioDto);
    }
}
