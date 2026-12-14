using GerenciadorDeTarefasAPI.Dtos.UsuarioDto;
using GerenciadorDeTarefasAPI.Entity;
using GerenciadorDeTarefasAPI.Services.Usuario;
using Microsoft.AspNetCore.Mvc;

namespace GerenciadorDeTarefasAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuarioController : ControllerBase
    {
        private readonly IUsuarioService _usuarioService;
        public UsuarioController(IUsuarioService usuarioService)
        {
            _usuarioService = usuarioService;
        }

        [HttpPost("Cadastrar")]
        public async Task<IActionResult> CadastrarUsuario([FromBody] CadatrarUsuarioDto usuarioDto)
        {
            var result = await _usuarioService.CadastrarUsuario(usuarioDto);
            if(!result.Status) return StatusCode(result.CodigoHttp, result);
            return StatusCode(StatusCodes.Status201Created, result);
        }

        [HttpGet("ListarUsuarios")]
        public async Task<IActionResult> ListarUsuarios()
        {
            var result = await _usuarioService.ListarUsuarios();
            return Responder(result);
        }

        [HttpGet("BuscarUsuarioPorUsername/{username}")]
        public async Task<IActionResult> BuscarUsuarioPorUsername(string username)
        {
            var result = await _usuarioService.BuscarUsuarioPorUsername(username);
            return Responder(result);
        }

        [HttpDelete("DeletarUsuario/{username}")]
        public async Task<IActionResult> DeletarUsuario(string username)
        {
            var result = await _usuarioService.DeletarUsuario(username);
            return Responder(result);
        }

        [HttpPut("EditarDadosUsuario/{username}")]
        public async Task<IActionResult> EditarDadosUsuario(string username, [FromBody] EditarDadosUsuarioDto editarDadosUsuarioDto)
        {
            var result = await _usuarioService.EditarDadosUsuario(username, editarDadosUsuarioDto);
            return Responder(result);
        }

        private IActionResult Responder<T>(ResponseEntity<T> resultado) =>
            resultado.Status ? Ok(resultado) : StatusCode(resultado.CodigoHttp, resultado);
    }
}
