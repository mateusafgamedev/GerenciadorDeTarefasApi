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

        //[HttpPost]
        //public async Task<IActionResult> CadastrarUsuario([FromBody] CadatrarUsuarioDto usuarioDto)
        //{
        //    var result = await _usuarioService.CadastrarUsuario(usuarioDto);
        //    if(!result.Status) return StatusCode(result.CodigoHttp, result);
        //    return StatusCode(StatusCodes.Status201Created, result);
        //}

        //[HttpGet]
        //public async Task<IActionResult> ListarUsuarios()
        //{
        //    var result = await _usuarioService.ListarUsuarios();
        //    return Responder(result);
        //}

        //[HttpGet("{username}")]
        //public async Task<IActionResult> BuscarUsuarioPorUsername(string username)
        //{
        //    var result = await _usuarioService.BuscarUsuarioPorUsername(username);
        //    return Responder(result);
        //}

        [HttpDelete("{username}")]
        public async Task<IActionResult> DeletarUsuario(string username) => 
            Responder(await _usuarioService.DeletarUsuario(username), StatusCodes.Status204NoContent);

        //[HttpPut("{username}")]
        //public async Task<IActionResult> EditarDadosUsuario(string username, [FromBody] EditarDadosUsuarioDto editarDadosUsuarioDto)
        //{
        //    //var result = await _usuarioService.EditarDadosUsuario(username, editarDadosUsuarioDto);
        //    //return Responder(result);
        //}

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

        private static int CodigoHttp(TipoDeErro? tipo) => tipo switch
        {
            TipoDeErro.NaoEncontrado => StatusCodes.Status404NotFound,
            TipoDeErro.Validacao => StatusCodes.Status400BadRequest,
            _ => StatusCodes.Status500InternalServerError
        };
        private IActionResult TraduzirErro(Resultado r) => r.Tipo switch
        {
            TipoDeErro.NaoEncontrado => NotFound(new ProblemDetails { Title = r.Mensagem, Status = 404 }),
            TipoDeErro.Validacao => ValidationProblem(new ValidationProblemDetails(
                r.Erros.ToDictionary(e => e.Key, e => e.Value.ToArray()))),
            _ => Problem(r.Mensagem)
        };
    }
}
