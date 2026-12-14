using GerenciadorDeTarefasAPI.Common;
using GerenciadorDeTarefasAPI.Data;
using GerenciadorDeTarefasAPI.Dtos.Respostas;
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
        public async Task<Resultado> CadastrarUsuario(CadatrarUsuarioDto usuarioDto)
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
                return Resultado.Falha(TipoDeErro.Validacao, "Ambos os campos do período de atividade devem ser preenchidos.");
            }

            using var transaction = await _context.Database.BeginTransactionAsync();

            var result = await _userManager.CreateAsync(usuario, usuarioDto.Senha);

            if (!result.Succeeded)
            {
                await transaction.RollbackAsync();
                return Resultado.FalhaValidacao(AgruparErros(result));
            }

            var rolesResult = await _userManager.AddToRolesAsync(usuario, new[] { Roles.User });

            if (!rolesResult.Succeeded)
            {
                await transaction.RollbackAsync();
                return Resultado.Falha(TipoDeErro.Inesperado, "Não foi possível concluir o cadastro do usuário.");
            }

            await transaction.CommitAsync();

            return Resultado.Ok("Usuário cadastrado com sucesso.");

        }

        public async Task<Resultado<List<ListarUsuariosDto>>> ListarUsuarios()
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
                        UserName = u.UserName,
                        Email = u.Email,
                        Role = r.Name,
                        PeriodoDeAtividadeInicio = u.PeriodoDeAtividadeInicio,
                        PeriodoDeAtividadeFim = u.PeriodoDeAtividadeFim,
                        DataDeCadastro = u.DataDeCadastro
                    }).ToListAsync();

            return Resultado<List<ListarUsuariosDto>>.Ok(usuarios);
        }

        public async Task<Resultado<ListarUsuariosDto>> BuscarUsuarioPorUsername(string username)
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
                    UserName = u.UserName,
                    Email = u.Email,
                    Role = r.Name,
                    PeriodoDeAtividadeInicio = u.PeriodoDeAtividadeInicio,
                    PeriodoDeAtividadeFim = u.PeriodoDeAtividadeFim,
                    DataDeCadastro = u.DataDeCadastro
                }).FirstOrDefaultAsync();

            if (usuario is null)
            {
                return Resultado<ListarUsuariosDto>.Falha(TipoDeErro.NaoEncontrado, "Usuário não encontrado. Verifique o nome de usuário.");
            }

            return Resultado<ListarUsuariosDto>.Ok(usuario);
        }

        public async Task<Resultado> DeletarUsuario(string username)
        {
            var usuario = await _userManager.FindByNameAsync(username);

            if (usuario is null)
            {
                return Resultado.Falha(TipoDeErro.NaoEncontrado, "Usuário não encontrado. Verifique o nome de usuário.");
            }

            var result = await _userManager.DeleteAsync(usuario);
            if (!result.Succeeded)
            {
                return Resultado.Falha(TipoDeErro.Inesperado, "Não foi possível remover o usuário.");
            }

            return Resultado.Ok("Usuário deletado com sucesso.");
        }

        public async Task<Resultado> EditarDadosUsuario(string username, EditarDadosUsuarioDto editarDadosUsuarioDto)
        {
            var usuario = await _userManager.FindByNameAsync(username);
            if (usuario is null)
            {
                return Resultado.Falha(TipoDeErro.NaoEncontrado, "Usuário não encontrado. Verifique o nome de usuário.");
            }

            var temInicio = editarDadosUsuarioDto.PeriodoDeAtividadeInicio.HasValue;
            var temFim = editarDadosUsuarioDto.PeriodoDeAtividadeFim.HasValue;

            if (!string.IsNullOrWhiteSpace(editarDadosUsuarioDto.Nome)) usuario.Nome = editarDadosUsuarioDto.Nome;
            if (!string.IsNullOrWhiteSpace(editarDadosUsuarioDto.Sobrenome)) usuario.Sobrenome = editarDadosUsuarioDto.Sobrenome;
            if (!string.IsNullOrWhiteSpace(editarDadosUsuarioDto.Username)) usuario.UserName = editarDadosUsuarioDto.Username;
            if (!string.IsNullOrWhiteSpace(editarDadosUsuarioDto.Email)) usuario.Email = editarDadosUsuarioDto.Email;

            if (temInicio && temFim)
            {
                usuario.PeriodoDeAtividadeInicio = editarDadosUsuarioDto.PeriodoDeAtividadeInicio.Value;
                usuario.PeriodoDeAtividadeFim = editarDadosUsuarioDto.PeriodoDeAtividadeFim.Value;

            }

            if (temInicio != temFim)
            {
                return Resultado.Falha(TipoDeErro.Validacao, "Ambos os campos do período de atividade devem ser preenchidos.");
            }

            if (!editarDadosUsuarioDto.TemAlteracao())
            {
                return Resultado.Falha(TipoDeErro.Validacao, "Nenhum campo foi alterado. Preencha o(s) campo(s) que deseja atualizar.");
            }

            if (!string.IsNullOrWhiteSpace(editarDadosUsuarioDto.NovaSenha) && string.IsNullOrWhiteSpace(editarDadosUsuarioDto.SenhaAtual))
            {
                return Resultado.FalhaValidacao(new() { ["SenhaAtual"] = new() { "A senha atual é obrigatória para alterar a senha." } });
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
                return Resultado.FalhaValidacao(AgruparErros(result, "NovaSenha"));

            }

            await transaction.CommitAsync();
            return Resultado.Ok("Dados do usuário atualizados com sucesso.");
        }

        private static Dictionary<string, List<string>> AgruparErros(IdentityResult result, string campoSenha = "Senha") =>
            result.Errors
                .GroupBy(e => MensagemDeErro(e.Code, campoSenha))
                .ToDictionary(g => g.Key, g => g.Select(x => x.Description).ToList());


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
