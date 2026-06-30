using Hospital.Shared.Models;
using Hospital.Shared.ViewModels.User;
using HospMSmvc.DTO;
using JwtAuth.Data;
using JwtAuth.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace JwtAuth.Services.Implementations;

public class AuthService : IAuthService
{
    private readonly HospitalManagementSContext _context;
    private readonly IConfiguration _config;

    public AuthService(HospitalManagementSContext context, IConfiguration config)
    {
        _context = context;
        _config = config;
    }

    public List<UserListVM> GetUsers()
    {
        return _context.user
            .Select(u => new UserListVM
            {
                Id = u.Id,
                UserLoginName = u.UserLoginName,
                Email = u.Email,
                Role = u.Role,
                IsActive = u.IsActive,
                StaffId = u.StaffId,
                DoctorId = u.DoctorId,
                CreatedAt = u.CreatedAt
            }).ToList();
    }

    public bool? ToggleStatus(int id)
    {
        var user = _context.user.Find(id);
        if (user == null) return null;

        user.IsActive = !user.IsActive;
        user.UpdatedAt = DateTime.Now;
        _context.SaveChanges();
        return user.IsActive;
    }

    public bool DeleteUser(int id)
    {
        var user = _context.user.Find(id);
        if (user == null) return false;

        user.IsActive = false;
        user.UpdatedAt = DateTime.Now;
        _context.SaveChanges();
        return true;
    }

    public string Register(Register register)
    {
        var existinguser = _context.user
            .FirstOrDefault(u => u.UserLoginName == register.UserLoginName || u.StaffId == register.StaffId);

        if (existinguser != null)
            return "User already exist with this user name or staffid.";


        int? staffId = register.StaffId;

        if (register.Role == "Doctor" && register.DoctorId.HasValue)
        {
            var staff = _context.staffMember.FirstOrDefault(s => s.DoctorId == register.DoctorId.Value);

            if (staff != null)
            {
                staffId = staff.Id;
            }
        }

        var passwordHasher = new PasswordHasher<User>();
        var user = new User
        {
            UserLoginName = register.UserLoginName,
            Email = register.Email,
            PasswordHash = passwordHasher.HashPassword(null, register.Password),
            Role = string.IsNullOrEmpty(register.Role) ? "Admin" : register.Role,  // ✅
            //StaffId = register.StaffId,
            StaffId = staffId,
            DoctorId = register.DoctorId,
            IsActive = true,  
            CreatedAt = DateTime.Now,
            UpdatedAt = DateTime.Now
        };

        _context.user.Add(user);
        _context.SaveChanges();
        return "User registered successfully";
    }

    //public TokenResponse Login(LoginRequest login)
    //{
    //    var user = _context.user.FirstOrDefault(u => u.UserLoginName == login.UserLoginName);
    //    if (user == null || !user.IsActive) return null;


    //    var passwordHasher = new PasswordHasher<User>();
    //    var result = passwordHasher.VerifyHashedPassword(user, user.PasswordHash, login.Password);
    //    if (result == PasswordVerificationResult.Failed) return null;

    //    var staff = _context.staffMember.FirstOrDefault(s => s.Id == user.StaffId);
    //    var doctor = _context.doctor.FirstOrDefault(d => d.Name == staff.Name);

    //    var token = GenerateToken(user);

    //    return new TokenResponse
    //    {
    //        Token = token,
    //        Expiration = DateTime.UtcNow.AddHours(2),
    //        StaffId = user.StaffId ?? 0,
    //        Role = user.Role ?? "Admin",
    //        Designation = staff?.Designation ?? "Admin",
    //        DoctorId = doctor?.Id ?? 0
    //    };
    //}

    public TokenResponse Login(LoginRequest login)
    {
        var user = _context.user.FirstOrDefault(u => u.UserLoginName == login.UserLoginName);
        if (user == null || !user.IsActive) return null;

        var passwordHasher = new PasswordHasher<User>();
        var result = passwordHasher.VerifyHashedPassword(user, user.PasswordHash, login.Password);
        if (result == PasswordVerificationResult.Failed) return null;

        var staff = _context.staffMember.FirstOrDefault(s => s.Id == user.StaffId);

        var token = GenerateToken(user);


        _context.userActivityLog.Add(new UserActivityLog
        {
            UserId = user.Id,
            ActionType = "Login",
            EntityName = "Authentication",
            Timestamp = DateTime.Now,
            CreatedAt = DateTime.Now
        });
        _context.SaveChanges();

        return new TokenResponse
        {
            Id = user.Id,
            Token = token,
            Expiration = DateTime.UtcNow.AddHours(2),
            StaffId = user.StaffId ?? 0,
            Role = user.Role ?? "Admin",
            Designation = staff?.Designation ?? "Admin",
            DoctorId = user.DoctorId ?? 0  
        };
    }

    private string GenerateToken(User user)
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.Name, user.UserLoginName),
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Role, user.Role)
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
             expires: DateTime.Now.AddHours(2),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}