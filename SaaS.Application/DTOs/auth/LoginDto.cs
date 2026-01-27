
namespace SaaS.Application.DTOs.auth
{
    public class LoginDto
    {

        public string Email { get; set; }
        public Guid OrganizationId { get; set; }
        public string Password { get; set; }
    }

}
