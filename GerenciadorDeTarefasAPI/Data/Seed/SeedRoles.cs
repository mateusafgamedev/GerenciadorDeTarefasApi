using GerenciadorDeTarefasAPI.Common;
using GerenciadorDeTarefasAPI.Entity;
using Microsoft.AspNetCore.Identity;

namespace GerenciadorDeTarefasAPI.Data.Seed
{
    public class SeedRoles(RoleManager<IdentityRole<Guid>> roleManager, ILogger<SeedRoles> logger)
    {
        public async Task InicializarRolesAsync()
        {
            foreach (var role in new[] { Roles.Admin, Roles.User })
            {
                if (await roleManager.RoleExistsAsync(role))
                {
                    continue;
                }

                var result = await roleManager.CreateAsync(new IdentityRole<Guid>(role));
                if (!result.Succeeded)
                    logger.LogError("Falha ao criar a role {Role}. Erros do Identity: {Erros}", 
                        role, result.DescreverErros());
            }
        }
    }
}
