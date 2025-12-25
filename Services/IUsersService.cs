using KnowledgeBase.Web.Models;

namespace KnowledgeBase.Web.Services;

public interface IUsersService
{
    Task<List<UserViewModel>> GetAllUsersAsync();
    Task<UserViewModel?> GetByIdUserAsync(int id);
    Task<UserViewModel> RegisterUserAsync(UserRegisterViewModel register);
    Task<UserViewModel?> LoginUserAsync(UserLoginViewModel login);
    Task<bool?> DeleteUserAsync(int id);
}