using GerenciadorDeTarefasAPI.Entity;
using Microsoft.AspNetCore.Identity;
using System.Net.NetworkInformation;

namespace GerenciadorDeTarefasAPI.Data
{
    public class SeedRoles
    {
        public static async Task InicializarRolesAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole<Guid>>>();

            foreach (var role in new[] {Roles.Admin, Roles.User})
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole<Guid>(role));
                }
            }

            var config = serviceProvider.GetRequiredService<IConfiguration>();
            var Username = config["Admin:Username"];
            var Email = config["Admin:Email"];
            var Senha = config["Admin:Senha"];
            var Nome = config["Admin:Nome"];
            var Sobrenome = config["Admin:Sobrenome"];
            int.TryParse(config["Admin:Idade"] ?? "0", out var idade);

            if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Email) 
                || string.IsNullOrWhiteSpace(Senha) || string.IsNullOrWhiteSpace(Nome) 
                || string.IsNullOrWhiteSpace(Sobrenome))
                return;

            var userManager = serviceProvider.GetRequiredService<UserManager<UsuarioEntity>>();
            if (await userManager.FindByNameAsync(Username) != null)
                return;

            var adminUser = new UsuarioEntity
            {
                UserName = Username,
                Email = Email,
                Nome = Nome,
                Sobrenome = Sobrenome,
                Idade = idade
            };

            var result = await userManager.CreateAsync(adminUser, Senha);
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(adminUser, Roles.Admin);
            }
        }

       
    }


}
