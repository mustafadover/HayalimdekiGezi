using Microsoft.AspNetCore.Identity;

namespace HayalimdekiGezi.Helpers
{
    public class TurkceIdentityErrorDescriber : IdentityErrorDescriber
    {
        public override IdentityError PasswordTooShort(int length)
            => new()
            {
                Code = nameof(PasswordTooShort),
                Description = $"Şifre en az {length} karakter olmalıdır."
            };

        public override IdentityError PasswordRequiresNonAlphanumeric()
            => new()
            {
                Code = nameof(PasswordRequiresNonAlphanumeric),
                Description = "Şifre en az bir özel karakter içermelidir (!, *, ? gibi)."
            };

        public override IdentityError PasswordRequiresDigit()
            => new()
            {
                Code = nameof(PasswordRequiresDigit),
                Description = "Şifre en az bir rakam içermelidir (0–9)."
            };

        public override IdentityError PasswordRequiresLower()
            => new()
            {
                Code = nameof(PasswordRequiresLower),
                Description = "Şifre en az bir küçük harf içermelidir (a–z)."
            };

        public override IdentityError PasswordRequiresUpper()
            => new()
            {
                Code = nameof(PasswordRequiresUpper),
                Description = "Şifre en az bir büyük harf içermelidir (A–Z)."
            };

        public override IdentityError PasswordRequiresUniqueChars(int uniqueChars)
            => new()
            {
                Code = nameof(PasswordRequiresUniqueChars),
                Description = $"Şifre en az {uniqueChars} farklı karakter içermelidir."
            };

        public override IdentityError DuplicateEmail(string email)
            => new()
            {
                Code = nameof(DuplicateEmail),
                Description = "Bu e-posta adresi zaten kullanılıyor."
            };

        public override IdentityError DuplicateUserName(string userName)
            => new()
            {
                Code = nameof(DuplicateUserName),
                Description = "Bu kullanıcı adı veya e-posta adresi zaten kullanılıyor."
            };

        public override IdentityError InvalidEmail(string? email)
            => new()
            {
                Code = nameof(InvalidEmail),
                Description = "Geçerli bir e-posta adresi girin."
            };

        public override IdentityError InvalidUserName(string? userName)
            => new()
            {
                Code = nameof(InvalidUserName),
                Description = "Kullanıcı adı olarak girilen e-posta adresi izin verilmeyen karakterler içeriyor."
            };
    }
}