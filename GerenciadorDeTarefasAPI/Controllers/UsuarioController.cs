using GerenciadorDeTarefasAPI.Common;
using GerenciadorDeTarefasAPI.Dtos.Respostas;
using GerenciadorDeTarefasAPI.Dtos.UsuarioDto;
using GerenciadorDeTarefasAPI.Services.Usuario;
using Microsoft.AspNetCore.Mvc;

namespace GerenciadorDeTarefasAPI.Controllers
{
    
    [ApiController]
    [Route("api/Usuarios")]
    public class UsuarioController : ControllerBase
    {
        private readonly IUsuarioService _usuarioService;
        public UsuarioController(IUsuarioService usuarioService)
        {
            _usuarioService = usuarioService;
        }

        [HttpPost]
        public async Task<IActionResult> CadastrarUsuario([FromBody] CadastrarUsuarioDto usuarioDto)
            => Responder(await _usuarioService.CadastrarUsuario(usuarioDto), StatusCodes.Status201Created);

        [HttpGet]
        public async Task<IActionResult> ListarUsuarios()
            => Responder(await _usuarioService.ListarUsuarios());

        [HttpGet("{username}")]
        public async Task<IActionResult> BuscarUsuarioPorUsername(string username) 
            => Responder(await _usuarioService.BuscarUsuarioPorUsername(username));

        [HttpDelete("{username}")]
        public async Task<IActionResult> DeletarUsuario(string username) 
            => Responder(await _usuarioService.DeletarUsuario(username), StatusCodes.Status200OK);

        [HttpPut("{username}")]
        public async Task<IActionResult> EditarDadosUsuario(string username, [FromBody] EditarDadosUsuarioDto editarDadosUsuarioDto) 
            => Responder(await _usuarioService.EditarDadosUsuario(username, editarDadosUsuarioDto));

        private IActionResult Responder(Resultado r, int statusSucesso = StatusCodes.Status200OK)
        {
            var response = new ApiResponse<string>
            {
                Status = r.Sucesso,
                Message = r.Mensagem,
                Erros = r.Erros
            };

            return StatusCode(r.Sucesso ? statusSucesso : CodigoHttp(r.Tipo), response);
        }

        private IActionResult Responder<T>(Resultado<T> r, int statusSucesso = StatusCodes.Status200OK)
        {
            var response = new ApiResponse<T>
            {
                Status = r.Sucesso,
                Message = r.Mensagem,
                Erros = r.Erros,
                Data = r.Valor
            };
            return StatusCode(r.Sucesso ? statusSucesso : CodigoHttp(r.Tipo), response);
        }

        private static int CodigoHttp(TipoDeErro? tipo) => tipo switch
        {
            TipoDeErro.NaoEncontrado => StatusCodes.Status404NotFound,
            TipoDeErro.Validacao => StatusCodes.Status400BadRequest,
            _ => StatusCodes.Status500InternalServerError
        };
 
    }
}
