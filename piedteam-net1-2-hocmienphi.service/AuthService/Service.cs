using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using piedteam_net1_2_hocmienphi.repository;
using piedteam_net1_2_hocmienphi.repository.entity;
using piedteam_net1_2_hocmienphi.service.Utils.JwtService;
using JwtTokenService =
    piedteam_net1_2_hocmienphi.service.Utils.JwtService.JwtService;

namespace piedteam_net1_2_hocmienphi.service.AuthService;

public class Service : IService
{
    private readonly AppDbContext _appDbContext;
    private readonly JwtOptions _jwtOptions;
    
    public Service(AppDbContext appDbContext, IOptions<JwtOptions> jwtOptions)
    {
        _appDbContext = appDbContext;
        _jwtOptions = jwtOptions.Value;
    }
    
    public async Task<Response.RegisterResponse> Register(Request.RegisterRequest request)
    {

        if (request.Role != "user" && request.Role != "seller")
        {
            throw new ArgumentException("Role should be user or seller");
        }

        var existedEmail = await _appDbContext.Users.AnyAsync(x =>
            x.Email == request.Email && x.IsDeleted == false);

        if (existedEmail)
        {
            throw new ArgumentException("Email has been used");
        }

        var user = new User
        {
            Id = Guid.NewGuid(),
            FirstName = request.FirstName,
            LastName =  request.LastName,
            Email = request.Email,
            Role = request.Role,
            Password = request.Password,
            IsDeleted = false
        };
        
        _appDbContext.Users.Add(user);
        await _appDbContext.SaveChangesAsync();
        
        return new Response.RegisterResponse
        {
            Id = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email,
            Role = user.Role
        };
    }

    public async Task<Response.LoginResponse> Login(Request.LoginRequest request)
    {
        var user = await _appDbContext.Users.FirstOrDefaultAsync(x =>
            x.Email.ToLower() == request.Email.ToLower() &&
            x.Password == request.Password &&
            x.IsDeleted == false);

        if (user == null)
        {
            throw new UnauthorizedAccessException("Email or password is incorrect");
        }

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role)
        };

        var accessToken = JwtTokenService.GenerateToken(claims, _jwtOptions);
        return new Response.LoginResponse
        {
            TokenType = "Bearer",
            AccessToken = accessToken,
            ExpiresInMinutes = _jwtOptions.ExpirationMinutes,
            User = new Response.LoginUserResponse
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                Role = user.Role
            }
        };
    }
}


