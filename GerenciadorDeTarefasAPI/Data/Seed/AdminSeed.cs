using GerenciadorDeTarefasAPI.Common;
using GerenciadorDeTarefasAPI.Data;
using GerenciadorDeTarefasAPI.Entity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace GerenciadorDeTarefasAPI.Data.Seed
{
    public class AdminSeed(UserManager<UsuarioEntity> userManager,
            AppDbContext context,
            IOptions<AdminOptions> options,
            ILogger<AdminSeed> logger)
    {

        public async Task CriarAdminAsync()
        {

            var admin = options.Value;

            if (!admin.EstaCompleto())
            {
                logger.LogWarning("Configuração de Admin incompleta. O usuário administrador não foi criado.");
                return;
            }

            if (await userManager.FindByNameAsync(admin.Username!) is not null)
                return;

            await using var transaction = await context.Database.BeginTransactionAsync();

            var adminUser = new UsuarioEntity
            {
                Nome = admin.Nome,
                Sobrenome = admin.Sobrenome,
                Email = admin.Email,
                UserName = admin.Username
            };            

            var result = await userManager.CreateAsync(adminUser, admin.Senha);
            if (!result.Succeeded)
            {
                await transaction.RollbackAsync();
                logger.LogError("Falha ao criar o admin {Username}. Erros do Identity: {Erros}", 
                    admin.Username, result.DescreverErros());
                return;
            }

            var rolesResult = await userManager.AddToRoleAsync(adminUser, Roles.Admin);
            if (!rolesResult.Succeeded)
            {
                await transaction.RollbackAsync();
                logger.LogError("Falha ao atribuir a role Admin a {Username}. Erros do Identity: {Erros}", 
                    admin.Username, rolesResult.DescreverErros());
                return;
            }

            await transaction.CommitAsync();
        }
    }
}
