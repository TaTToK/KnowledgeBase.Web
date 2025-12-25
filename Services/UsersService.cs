using System.Net;
using System.Text;
using System.Text.Json;
using KnowledgeBase.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace KnowledgeBase.Web.Services;

public class UsersService : IUsersService
{
    private readonly HttpClient httpClient;

    public UsersService(HttpClient httpClient)
    {
        this.httpClient = httpClient;
    }

    public async Task<List<UserViewModel>> GetAllUsersAsync()
    {
        var response = await httpClient.GetAsync("User");
        response.EnsureSuccessStatusCode();

        var content = await response.Content.ReadAsStringAsync();
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

        return JsonSerializer.Deserialize<List<UserViewModel>>(content, options) ?? new List<UserViewModel>();
    }

    public async Task<UserViewModel?> GetByIdUserAsync(int id)
    {
        var response = await httpClient.GetAsync($"User/{id}");
        if (response.StatusCode == HttpStatusCode.NotFound) return null;
        response.EnsureSuccessStatusCode();

        var content = await response.Content.ReadAsStringAsync();
        var options = new JsonSerializerOptions {PropertyNameCaseInsensitive = true};

        return JsonSerializer.Deserialize<UserViewModel>(content, options)!;
    }

    public async Task<UserViewModel> RegisterUserAsync(UserRegisterViewModel register)
    {
        var response = await httpClient.PostAsJsonAsync("User/register", register);
        response.EnsureSuccessStatusCode();

        var content = await response.Content.ReadAsStringAsync();
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

        return JsonSerializer.Deserialize<UserViewModel>(content, options)!;
    }

    public async Task<UserViewModel?> LoginUserAsync(UserLoginViewModel login)
    {
        var response = await httpClient.PostAsJsonAsync("User/login", login);

        if (!response.IsSuccessStatusCode) return null;

        var content = await response.Content.ReadAsStringAsync();
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

        return JsonSerializer.Deserialize<UserViewModel>(content, options)!;
    }

    public async Task<bool?> DeleteUserAsync(int id)
    {
        var response = await httpClient.DeleteAsync(id.ToString());
        if (response.StatusCode == HttpStatusCode.NotFound) return false;
        response.EnsureSuccessStatusCode();

        return true;
    }
}