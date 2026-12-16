using Microsoft.AspNetCore.Identity;

namespace GerenciadorDeTarefasAPI.Common
{
    public static class IdentityResultExtensions
    {        public static string DescreverErros(this IdentityResult result) =>
            string.Join("; ", result.Errors.Select(e => $"{e.Code}: {e.Description}"));
    }
}
