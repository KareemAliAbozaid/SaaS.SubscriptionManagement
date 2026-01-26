using AutoMapper;
using SaaS.Application.DTOs.auth;
using SaaS.Application.Interfaces;
using SaaS.Domain.Entities;

namespace SaaS.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IRepository<User> _users;
        private readonly IRepository<Organization> _orgs;
        private readonly IPasswordHasher _hasher;
        private readonly IJwtTokenGenerator _jwt;
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public AuthService(
            IRepository<User> users,
            IRepository<Organization> orgs,
            IPasswordHasher hasher,
            IJwtTokenGenerator jwt,
            IUnitOfWork uow,
            IMapper mapper)
        {
            _users = users;
            _orgs = orgs;
            _hasher = hasher;
            _jwt = jwt;
            _uow = uow;
            _mapper = mapper;
        }

        public async Task<AuthResultDto> RegisterAsync(RegisterDto dto)
        {
            var org = new Organization(dto.OrganizationName);
            await _orgs.AddAsync(org);

            var user = _mapper.Map<User>(dto);

            user = new User(
                org.Id,
                dto.Email,
                _hasher.Hash(dto.Password));

            await _users.AddAsync(user);
            await _uow.SaveChangesAsync();

            var result = _mapper.Map<AuthResultDto>(user);
            result.Token = _jwt.Generate(user);
            result.OrganizationId = org.Id;

            return result;
        }

        public async Task<AuthResultDto> LoginAsync(LoginDto dto)
        {
            var user = (await _users.GetAllAsync())
                .FirstOrDefault(x => x.Email == dto.Email);

            if (user == null || !_hasher.Verify(dto.Password, user.PasswordHash))
                throw new Exception("Invalid credentials");

            var result = _mapper.Map<AuthResultDto>(user);
            result.Token = _jwt.Generate(user);
            result.OrganizationId = user.OrganizationId;

            return result;
        }
    }


}
