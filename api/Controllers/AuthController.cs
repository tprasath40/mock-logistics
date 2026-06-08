using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DotnetLogistics.Data;
using DotnetLogistics.DTOs;
using DotnetLogistics.Models;
using Microsoft.Extensions.ObjectPool;
using System.Text.Json;
using System.Text;




[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly JwtTokenGenerator _tokenGenerator;

    private readonly ILogger<AuthController> _logger;


    public AuthController(ApplicationDbContext context, JwtTokenGenerator tokenGenerator, ILogger<AuthController> logger)
    {
        _context = context;
        _tokenGenerator = tokenGenerator;
        _logger = logger;

    }


    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDto request)
    {
        if (_context.RegisteredUsers.Any(u => u.Email == request.Email))
        {
            return BadRequest("User already exists");
        }

            CreatePasswordHash(request.Password, out byte[] passwordHash, out byte[] passwordSalt);


        var user = new User
        {

            Email = request.Email.Trim().ToLower(),
            Name = request.Name,
            CreatedAt = DateTime.UtcNow,
            Role = "User",
            PasswordHash = Convert.ToBase64String(passwordHash),
            PasswordSalt = Convert.ToBase64String(passwordSalt)
        };

        await _context.RegisteredUsers.AddAsync(user);
        await _context.SaveChangesAsync();

        return Ok("User registered successfully");
    }

    private void CreatePasswordHash(string password, out byte[] passwordHash, out byte[] passwordSalt)
    {
        using var hmac = new System.Security.Cryptography.HMACSHA512();
        passwordSalt = hmac.Key; // Just assign key as byte[]
        passwordHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password)); // Also byte[]
    }


    [HttpPost("login")]
    public async Task<IActionResult> login(LoginDto loginData)
    {
        _logger.LogInformation("Login attempt for user: {Email}", loginData.Email);


        var userData = await _context.RegisteredUsers.FirstOrDefaultAsync(u => u.Email == loginData.Email);
        Console.WriteLine(JsonSerializer.Serialize(userData));
        if (userData == null)
        {
            _logger.LogInformation("No user found for email: {Email}", loginData.Email);
            return Unauthorized("Check userName and password");
        }

        var storedSalt = Convert.FromBase64String(userData.PasswordSalt);
        var storedHash = Convert.FromBase64String(userData.PasswordHash);
        using var hmac = new System.Security.Cryptography.HMACSHA512(storedSalt);
        var computedHash = hmac.ComputeHash(System.Text.Encoding.UTF8.GetBytes(loginData.Password));

        Console.WriteLine($"StoredSalt: {userData.PasswordSalt}");
        Console.WriteLine($"StoredHash: {userData.PasswordHash}");
        Console.WriteLine($"ComputedHash: {Convert.ToBase64String(computedHash)}");

        if (!computedHash.SequenceEqual(storedHash))
        {
            return Unauthorized("Invalid email or password");
        }

        var token = _tokenGenerator.GenerateToken(userData.Id.ToString(), userData.Email, userData.Role);
        Console.WriteLine("User logged in successfully");

        return Ok(new { accessToken = token });
    }
}
