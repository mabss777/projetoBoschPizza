using BoschPizza.Data;
using BoschPizza.Models;
using BoschPizza.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
 
namespace BoschPizza.Controllers;
 
[ApiController]
 
[Route("auth")]
public class AuthController : ControllerBase
{
    private readonly IConfiguration _configuration;
    private readonly TokenService _tokenService;
    private readonly AppDbContext _context;
 
    // Metodo construtor
    public AuthController(IConfiguration configuration, TokenService tokenService, AppDbContext context)
    {
        _configuration = configuration;
        _tokenService = tokenService;
        _context = context;
    }
 
    [HttpPost("login")]
    public IActionResult Login(UserLogin login)
    {
    var user = _context.UserLogins.FirstOrDefault(u => u.Username == login.Username);

    if (user == null)
    {
        return Unauthorized(new { message = "Usuário não encontrado" });
    }

    var hasher = new PasswordHasher<UserLogin>();
    var result = hasher.VerifyHashedPassword(user, user.Password, login.Password);

    if(result == PasswordVerificationResult.Failed)
    {
        return Unauthorized(new { message = "Senha inválida"});
    }

    var key = _configuration["Jwt:Key"]!;
    var issuer = _configuration["Jwt:Issuer"]!;
    var audience = _configuration["Jwt:Audience"]!;

    var token = _tokenService.GenerateToken(user.Username, key, issuer, audience);

    return Ok(new { token });
    }

    [HttpPost("register")]
    public IActionResult Register(UserLogin register)
    {
        // verifica se já existe usuário com mesmo username
        var existingUser = _context.UserLogins
            .FirstOrDefault(u => u.Username == register.Username);

        if (existingUser != null)
        {
            return BadRequest(new { message = "Usuário já existe" });
        }

        // cria novo usuário
       var hasher = new PasswordHasher<UserLogin>();

       var newUser = new UserLogin
       {
        Username = register.Username,
        Password = hasher.HashPassword(null, register.Password)
       };

        _context.UserLogins.Add(newUser);
        _context.SaveChanges();

        return Ok(new { message = "Usuário cadastrado com sucesso" });
    }

    [HttpGet]
    public async Task<ActionResult<List<UserLogin>>> GetAll()
    {
        return await _context.UserLogins.ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<UserLogin>> Get(int id)
    {
        var user = await _context.UserLogins.FindAsync(id);

        if (user is null)
            return NotFound();

        return user;
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
    
        var user = await _context.UserLogins.FindAsync(id);

        if (user is null)
            return NotFound(new { message = "Usuário não encontrado" });

        _context.UserLogins.Remove(user);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UserLogin userUpdate)
    {
        // Verifica se o ID da URL bate com o do corpo
        if (id != userUpdate.Id)
            return BadRequest(new { message = "ID inválido" });

        // Busca o usuário no banco
        var user = await _context.UserLogins.FindAsync(id);

        // Se não existir
        if (user is null)
            return NotFound(new { message = "Usuário não encontrado" });

        // Verifica username duplicado
        var existingUser = _context.UserLogins
            .FirstOrDefault(u => u.Username == userUpdate.Username && u.Id != id);

        if (existingUser != null)
            return BadRequest(new { message = "Username já está em uso" });

        // Cria o hasher
        var hasher = new PasswordHasher<UserLogin>();

        // Atualiza os dados
        user.Username = userUpdate.Username;
        user.Password = hasher.HashPassword(user, userUpdate.Password);

        // Salva no banco
        await _context.SaveChangesAsync();

        return NoContent();
    }
}