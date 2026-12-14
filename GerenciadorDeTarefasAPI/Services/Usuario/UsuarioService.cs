using GerenciadorDeTarefasAPI.Data;
using GerenciadorDeTarefasAPI.Dtos.UsuarioDto;
using GerenciadorDeTarefasAPI.Entity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace GerenciadorDeTarefasAPI.Services.Usuario
{
    public class UsuarioService : IUsuarioService
    {
        private readonly UserManager<UsuarioEntity> _userManager;
        private readonly AppDbContext _context;
        private readonly ILogger<UsuarioService> _logger;

        public UsuarioService(UserManager<UsuarioEntity> userManager, AppDbContext context, ILogger<UsuarioService> logger)
        {
            _userManager = userManager;
            _context = context;
            _logger = logger;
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
                    Email = usuarioDto.Email,
                    UserName = usuarioDto.Username,
                    PeriodoDeAtividadeInicio = usuarioDto.PeriodoDeAtividadeInicio,
                    PeriodoDeAtividadeFim = usuarioDto.PeriodoDeAtividadeFim
                };

                if (usuario.PeriodoDeAtividadeInicio.HasValue != usuario.PeriodoDeAtividadeFim.HasValue)
                {
                    response.Status = false;
                    response.Message = "Ambos os campos do período de atividade devem ser preenchidos.";
                    return response;
                }

                using var transaction = await _context.Database.BeginTransactionAsync();

                var result = await _userManager.CreateAsync(usuario, usuarioDto.Senha);

                if (!result.Succeeded)
                {
                    await transaction.RollbackAsync();
                    response.Status = false;
                    response.Message = "Verifique os campos informados.";
                    response.Erros = result.Errors
                        .GroupBy(e => MensagemDeErro(e.Code))
                        .ToDictionary(g => g.Key, g => g.Select(x => x.Description).ToList());
                    return response;
                }

                var rolesResult = await _userManager.AddToRolesAsync(usuario, new[] { Roles.User });

                if (!rolesResult.Succeeded)
                {
                    await transaction.RollbackAsync();
                    response.Status = false;
                    response.Message = "Não foi possível concluir cadastro do usuario";
                    response.CodigoHttp = StatusCodes.Status500InternalServerError;
                    return response;
                }

                await transaction.CommitAsync();

                response.Message = "Usuário cadastrado com sucesso.";
                response.Status = true;
                return response;

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao cadastrar usuário");
                response.Message = "Ocorreu um erro ao tentar cadastrar o usuário.";
                response.Status = false;
                response.CodigoHttp = StatusCodes.Status500InternalServerError;
                return response;
            }
        }

        public async Task<ResponseEntity<List<ListarUsuariosDto>>> ListarUsuarios()
        {
            ResponseEntity<List<ListarUsuariosDto>> response = new ResponseEntity<List<ListarUsuariosDto>>();
            try
            {

                var usuarios = await (
                        from u in _context.Users
                        join ur in _context.UserRoles on u.Id equals ur.UserId
                        join r in _context.Roles on ur.RoleId equals r.Id
                        orderby u.UserName
                        select new ListarUsuariosDto
                        {
                            Id = u.Id,
                            Nome = u.Nome,
                            Sobrenome = u.Sobrenome,
                            Role = r.Name,
                            PeriodoDeAtividadeInicio = u.PeriodoDeAtividadeInicio,
                            PeriodoDeAtividadeFim = u.PeriodoDeAtividadeFim,
                            UserName = u.UserName,
                            Email = u.Email,
                            DataDeCadastro = u.DataDeCadastro
                        }).ToListAsync();

                response.Data = usuarios;
                response.Status = true;
                return response;

            } catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao listar usuários");
                response.Message = "Ocorreu um erro ao tentar listar os usuários.";
                response.Status = false;
                response.CodigoHttp = StatusCodes.Status500InternalServerError;
                return response;
            }
        }

        public async Task<ResponseEntity<ListarUsuariosDto>> BuscarUsuarioPorUsername(string username)
        {
            ResponseEntity<ListarUsuariosDto> response = new ResponseEntity<ListarUsuariosDto>();
            try
            {
                var usuario = await (
                    from u in _context.Users
                    join ur in _context.UserRoles on u.Id equals ur.UserId
                    join r in _context.Roles on ur.RoleId equals r.Id
                    where u.UserName == username
                    select new ListarUsuariosDto
                    {
                        Id = u.Id,
                        Nome = u.Nome,
                        Sobrenome = u.Sobrenome,
                        Role = r.Name,
                        PeriodoDeAtividadeInicio = u.PeriodoDeAtividadeInicio,
                        PeriodoDeAtividadeFim = u.PeriodoDeAtividadeFim,
                        UserName = u.UserName,
                        Email = u.Email,
                        DataDeCadastro = u.DataDeCadastro
                    }).FirstOrDefaultAsync();

                if (usuario == null)
                {
                    response.Status = false;
                    response.Message = "Usuário não encontrado. Verifique o nome de usuário.";
                    response.CodigoHttp = StatusCodes.Status404NotFound;
                    return response;
                }

                response.Data = usuario;
                response.Status = true;
                return response;

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar usuário");
                response.Message = "Ocorreu um erro ao tentar buscar o usuário.";
                response.Status = false;
                response.CodigoHttp = StatusCodes.Status500InternalServerError;
                return response;
            }
        }

        public async Task<ResponseEntity<string>> DeletarUsuario(string username)
        {
            ResponseEntity<string> response = new ResponseEntity<string>();
            try
            {
                var usuario = await _userManager.FindByNameAsync(username);

                if (usuario == null)
                {
                    response.Status = false;
                    response.Message = "Usuário não encontrado. Verifique o nome de usuário.";
                    response.CodigoHttp = StatusCodes.Status404NotFound;
                    return response;
                }

                await using var transaction = await _context.Database.BeginTransactionAsync();

                var roleUsuario = await _userManager.GetRolesAsync(usuario);
                var roleResult = await _userManager.RemoveFromRolesAsync(usuario, roleUsuario);

                if (!roleResult.Succeeded)
                {
                    await transaction.RollbackAsync();
                    response.Status = false;
                    response.Message = "Não foi possível remover o usuário das roles.";
                    response.CodigoHttp = StatusCodes.Status500InternalServerError;
                    return response;
                }

                var result = await _userManager.DeleteAsync(usuario);
                if (!result.Succeeded)
                {
                    await transaction.RollbackAsync();
                    response.Status = false;
                    response.Message = "Não foi possível deletar o usuário.";
                    response.CodigoHttp = StatusCodes.Status500InternalServerError;
                    return response;
                }

                await transaction.CommitAsync();

                response.Status = true;
                response.Message = "Usuário deletado com sucesso.";
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao deletar usuário");
                response.Message = "Ocorreu um erro ao tentar deletar o usuário.";
                response.Status = false;
                response.CodigoHttp = StatusCodes.Status500InternalServerError;
                return response;
            }
        }

        public async Task<ResponseEntity<string>> EditarDadosUsuario(string username, EditarDadosUsuarioDto editarDadosUsuarioDto)
        {
            ResponseEntity<string> response = new ResponseEntity<string>();
            try
            {
                var usuario = await _userManager.FindByNameAsync(username);
                if (usuario == null)
                {
                    response.Status = false;
                    response.Message = "Usuário não encontrado. Verifique o nome de usuário.";
                    response.CodigoHttp = StatusCodes.Status404NotFound;
                    return response;
                }

                if (!string.IsNullOrWhiteSpace(editarDadosUsuarioDto.Nome)) usuario.Nome = editarDadosUsuarioDto.Nome;
                if (!string.IsNullOrWhiteSpace(editarDadosUsuarioDto.Sobrenome)) usuario.Sobrenome = editarDadosUsuarioDto.Sobrenome;
                if (!string.IsNullOrWhiteSpace(editarDadosUsuarioDto.Username)) usuario.UserName = editarDadosUsuarioDto.Username;
                if (!string.IsNullOrWhiteSpace(editarDadosUsuarioDto.Email)) usuario.Email = editarDadosUsuarioDto.Email;

                if (editarDadosUsuarioDto.PeriodoDeAtividadeInicio.HasValue && editarDadosUsuarioDto.PeriodoDeAtividadeFim.HasValue)
                {
                    usuario.PeriodoDeAtividadeInicio = editarDadosUsuarioDto.PeriodoDeAtividadeInicio.Value;
                    usuario.PeriodoDeAtividadeFim = editarDadosUsuarioDto.PeriodoDeAtividadeFim.Value;

                } else if (editarDadosUsuarioDto.PeriodoDeAtividadeInicio.HasValue || editarDadosUsuarioDto.PeriodoDeAtividadeFim.HasValue)
                {
                    response.Status = false;
                    response.Message = "Ambos os campos do período de atividade devem ser preenchidos.";
                    return response;
                }

                if (!editarDadosUsuarioDto.TemAlteracao())
                {
                    response.Status = false;
                    response.Message = "Nenhuma alteração foi feita. Preencha o(s) campo(s) que deseja atualizar.";
                    return response;
                }

                if (!string.IsNullOrWhiteSpace(editarDadosUsuarioDto.NovaSenha) && string.IsNullOrWhiteSpace(editarDadosUsuarioDto.SenhaAtual))
                {
                    response.Status = false;
                    response.Message = "Verifique os campos informados.";
                    response.Erros = new() { ["SenhaAtual"] =  new List<string>{ "A senha atual é obrigatória para alterar a senha." } };
                    return response;
                }

                await using var transaction = await _context.Database.BeginTransactionAsync();

                var result = await _userManager.UpdateAsync(usuario);
                if (result.Succeeded && !string.IsNullOrWhiteSpace(editarDadosUsuarioDto.NovaSenha))
                {
                    result = await _userManager.ChangePasswordAsync(usuario, editarDadosUsuarioDto.SenhaAtual, editarDadosUsuarioDto.NovaSenha);
                }

                if (!result.Succeeded)
                {
                    await transaction.RollbackAsync();
                    response.Status = false;
                    response.Message = "Verifique os campos informados.";
                    response.Erros = result.Errors
                        .GroupBy(e => MensagemDeErro(e.Code, "NovaSenha"))
                        .ToDictionary(g => g.Key, g => g.Select(x => x.Description).ToList());
                    return response;

                }

                await transaction.CommitAsync();
                response.Status = true;
                response.Message = "Dados do usuário atualizados com sucesso.";
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ocorreu um erro ao editar os dados do usuário.");
                response.Message = "Ocorreu um erro ao editar os dados do usuário.";
                response.Status = false;
                response.CodigoHttp = StatusCodes.Status500InternalServerError;
                return response;
            }
        }

        private static string MensagemDeErro(string code, string campoSenha = "Senha") => code switch
        {
            "DuplicateEmail" or "InvalidEmail" => "Email",
            "DuplicateUserName" => "Username",
            "PasswordMismatch" => "SenhaAtual",
            _ when code.StartsWith("Password") => campoSenha,
            _ => "Geral"
        };
    }
}
