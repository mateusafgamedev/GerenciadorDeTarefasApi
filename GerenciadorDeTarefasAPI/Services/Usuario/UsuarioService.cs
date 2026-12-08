using GerenciadorDeTarefasAPI.Data;
using GerenciadorDeTarefasAPI.Dtos.UsuarioDto;
using GerenciadorDeTarefasAPI.Entity;
using Microsoft.AspNetCore.Identity;

namespace GerenciadorDeTarefasAPI.Services.Usuario
{
    public class UsuarioService : IUsuarioService
    {
        private readonly UserManager<UsuarioEntity> _userManager;

        public UsuarioService(UserManager<UsuarioEntity> userManager)
        {
            _userManager = userManager;
        }
        public async Task<ResponseEntity<string>> CadastrarUsuario(CadatrarUsuarioDto usuarioDto)
        {
            ResponseEntity<string> response = new ResponseEntity<string>();
            try
            {
                var usuario = new UsuarioEntity
                {
                    Nome = usuarioDto.Nome,
                    Sobrenome = usuarioDto.Sobrenome,
                    Idade = usuarioDto.Idade,
                    Email = usuarioDto.Email,
                    UserName = usuarioDto.Username,
                    PeriodoDeAtividadeInicio = usuarioDto.PeriodoDeAtividadeInicio,
                    PeriodoDeAtividadeFim = usuarioDto.PeriodoDeAtividadeFim,
                    DataDeCadastro = usuarioDto.DataDeCadastro,
                };

                var result = await _userManager.CreateAsync(usuario, usuarioDto.Senha);

                if (!result.Succeeded)
                {
                    response.Status = false;
                    response.Message = string.Join(", ", result.Errors.Select(e => e.Description));
                    return response;
                }

                var rolesResult = await _userManager.AddToRolesAsync(usuario, new[] { Roles.User });

                if (!rolesResult.Succeeded)
                {
                    await _userManager.DeleteAsync(usuario); 
                    response.Status = false;
                    response.Message = "Não foi possível concluir cadastro do usuario";
                    return response;
                }

                response.Message = "Usuário cadastrado com sucesso.";
                return response;

            }
            catch (Exception ex)
            {
                response.Message = ex.Message;
                response.Status = false;
                return response;
            }
        }
    }
}
