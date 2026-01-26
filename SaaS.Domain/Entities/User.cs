using SaaS.Domain.Base;
using SaaS.Domain.Enums;

namespace SaaS.Domain.Entities
{
    public class User : TenantEntity
    {
        public string Email { get; private set; }
        public string PasswordHash { get; private set; }
        public UserRole Role { get; private set; }
        public bool IsEmailConfirmed { get; private set; }
        public bool IsActive { get; private set; }


        private User() { }


        public User(Guid organizationId, string email, string passwordHash)
        {
            OrganizationId = organizationId;
            Email = email;
            PasswordHash = passwordHash;
            Role = UserRole.User;
            IsActive = true;
            IsEmailConfirmed = false;
        }


        public void ConfirmEmail()
        {
            IsEmailConfirmed = true;
        }
    }
}
