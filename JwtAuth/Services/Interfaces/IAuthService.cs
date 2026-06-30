using Hospital.Shared.ViewModels.User;
using HospMSmvc.DTO;

namespace JwtAuth.Services.Interfaces;

public interface IAuthService
{
    // Users
    List<UserListVM> GetUsers();
    bool? ToggleStatus(int id);
    bool DeleteUser(int id);

    // Auth
    string Register(Register register);
    TokenResponse Login(LoginRequest login);
}
