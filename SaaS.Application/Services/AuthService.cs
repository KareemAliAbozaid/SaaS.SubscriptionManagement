using SaaS.Application.DTOs.auth;
using SaaS.Application.Interfaces;
using SaaS.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace SaaS.Application.Services;

public class AuthService : IAuthService
{
    private readonly IRepository<User> _users;
    private readonly IRepository<Organization> _orgs;
    private readonly IPasswordHasher _hasher;
    private readonly IJwtTokenGenerator _jwt;
    private readonly IUnitOfWork _uow;
    private readonly ILogger<AuthService> _logger;

    public AuthService(
        IRepository<User> users,
        IRepository<Organization> orgs,
        IPasswordHasher hasher,
        IJwtTokenGenerator jwt,
        IUnitOfWork uow,
        ILogger<AuthService> logger)
    {
        _users = users;
        _orgs = orgs;
        _hasher = hasher;
        _jwt = jwt;
        _uow = uow;
        _logger = logger;
    }

    // ================= REGISTER =================

    public async Task<AuthResultDto> RegisterAsync(RegisterDto dto)
    {
        var email = NormalizeEmail(dto.Email);

        _logger.LogInformation("Register attempt for {Email}", email);

        var org = new Organization(dto.OrganizationName.Trim());
        await _orgs.AddAsync(org);

        // check duplicate inside tenant
        var existing = await _users.GetAsync(x =>
            x.OrganizationId == org.Id &&
            x.Email == email);

        if (existing != null)
        {
            _logger.LogWarning("Duplicate email {Email}", email);
            throw new AuthConflictException();
        }

        var user = new User(
            org.Id,
            email,
            _hasher.Hash(dto.Password));

        await _users.AddAsync(user);
        await _uow.SaveChangesAsync();

        _logger.LogInformation("User registered {Email}", email);

        return new AuthResultDto
        {
            Token = _jwt.Generate(user),
            OrganizationId = org.Id
        };
    }

    // ================= LOGIN =================

    public async Task<AuthResultDto> LoginAsync(LoginDto dto)
    {
        var email = NormalizeEmail(dto.Email);

        _logger.LogInformation("Login attempt {Email} Org {Org}", email, dto.OrganizationId);

        var user = await _users.GetAsync(x =>
            x.OrganizationId == dto.OrganizationId &&
            x.Email == email);

        if (user == null || !_hasher.Verify(dto.Password, user.PasswordHash))
        {
            _logger.LogWarning("Invalid login {Email}", email);
            throw new AuthUnauthorizedException();
        }

        _logger.LogInformation("Login success {Email}", email);

        return new AuthResultDto
        {
            Token = _jwt.Generate(user),
            OrganizationId = user.OrganizationId
        };
    }

    private static string NormalizeEmail(string email)
        => email.Trim().ToLowerInvariant();
}


// ================= DOMAIN EXCEPTIONS =================

public class AuthUnauthorizedException : Exception { }

public class AuthConflictException : Exception { }
