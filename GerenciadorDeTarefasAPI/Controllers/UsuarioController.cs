using GerenciadorDeTarefasAPI.Dtos.UsuarioDto;
using GerenciadorDeTarefasAPI.Services.Usuario;
using Microsoft.AspNetCore.Http;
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
            if(!result.Status) return BadRequest(result);
            return Ok(result);
        }

        [HttpGet("ListarUsuarios")]
        public async Task<IActionResult> ListarUsuarios()
        {
            var result = await _usuarioService.ListarUsuarios();
            if(!result.Status) return BadRequest(result);
            return Ok(result);
        }

        [HttpGet("BuscarUsuarioPorUsername/{username}")]
        public async Task<IActionResult> BuscarUsuarioPorUsername(string username)
        {
            var result = await _usuarioService.BuscarUsuarioPorUsername(username);
            if (!result.Status) return BadRequest(result);
            return Ok(result);
        }

        [HttpDelete("DeletarUsuario/{username}")]
        public async Task<IActionResult> DeletarUsuario(string username)
        {
            var result = await _usuarioService.DeletarUsuario(username);
            if (!result.Status) return BadRequest(result);
            return Ok(result);
        }

        [HttpPut("EditarDadosUsuario/{usuarioId}")]
        public async Task<IActionResult> EditarDadosUsuario(string usuarioId, [FromBody] EditarDadosUsuarioDto editarDadosUsuarioDto)
        {
            var result = await _usuarioService.EditarDadosUsuario(usuarioId, editarDadosUsuarioDto);
            if (!result.Status) return BadRequest(result);
            return Ok(result);
        }
    }
}
