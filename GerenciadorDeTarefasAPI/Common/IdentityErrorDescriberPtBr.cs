using Microsoft.AspNetCore.Identity;

namespace GerenciadorDeTarefasAPI.Common
{
    public class IdentityErrorDescriberPtBr : IdentityErrorDescriber
    {
        public override IdentityError DuplicateEmail(string email) => 
            new() { Code = nameof(DuplicateEmail), Description = $"E-mail '{email}' já cadastrado." };
        public override IdentityError InvalidEmail(string? email) =>
            new() { Code = nameof(InvalidEmail), Description = $"Formato de email '{email}' inválido" };
        public override IdentityError DuplicateUserName(string userName) =>
            new() { Code = nameof(DuplicateUserName), Description = $"Nome de usuário '{userName}' já cadastrado." };
        public override IdentityError InvalidUserName(string? userName) =>
            new() { Code = nameof(InvalidUserName), Description = $"Formato de nome de usuário '{userName}' inválido" };
        public override IdentityError PasswordRequiresLower() => 
            new() { Code = nameof(PasswordRequiresLower), Description = "A senha deve conter pelo menos uma letra minúscula." };
        public override IdentityError PasswordRequiresUpper() =>
            new() { Code = nameof(PasswordRequiresUpper), Description = "A senha deve conter pelo menos uma letra maiúscula." };
        public override IdentityError PasswordRequiresDigit() => 
            new() { Code = nameof(PasswordRequiresDigit), Description = "A senha deve conter pelo menos um dígito." };
        public override IdentityError PasswordRequiresNonAlphanumeric() =>
            new() { Code = nameof(PasswordRequiresNonAlphanumeric), Description = "A senha deve conter pelo menos um caractere não alfanumérico." };
        public override IdentityError PasswordRequiresUniqueChars(int uniqueChars) =>
            new() { Code = nameof(PasswordRequiresUniqueChars), Description = $"A senha deve conter pelo menos {uniqueChars} caracteres únicos." };
        public override IdentityError PasswordTooShort(int length) =>
            new() { Code = nameof(PasswordTooShort), Description = $"A senha deve conter pelo menos {length} caracteres." };
        public override IdentityError PasswordMismatch() =>
            new() { Code = nameof(PasswordMismatch), Description = "Senha atual incorreta." };

    }
}
