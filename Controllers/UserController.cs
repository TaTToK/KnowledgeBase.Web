using KnowledgeBase.Web.Models;
using KnowledgeBase.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace KnowledgeBase.Web.Controllers;

public class UserController : Controller
{
    private readonly IUsersService service;

    public UserController(IUsersService service)
    {
        this.service = service;
    }

    public async Task<IActionResult> Index()
    {
        var users = await service.GetAllUsersAsync();

        return View(users);
    }

    public async Task<IActionResult> Get(int id)
    {
        var user = await service.GetByIdUserAsync(id);
        if (user == null) return NotFound();

        return View(user);
    }

    public async Task<IActionResult> Register()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Register(UserRegisterViewModel model)
    {
        if (!ModelState.IsValid) return View();

        var user = await service.RegisterUserAsync(model);

        return RedirectToAction(nameof(Login));
    }

    public async Task<IActionResult> Login()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(UserLoginViewModel model)
    {
        if (!ModelState.IsValid) return View();

        var user = await service.LoginUserAsync(model);
        if (user == null)
        {
            ModelState.AddModelError(string.Empty, "Неверный логин или пароль");
            return View(model);
        }

        return RedirectToAction(nameof(ArticleController.Index), "Article");
    }

    public async Task<IActionResult> Logout()
    {
        return RedirectToAction(nameof(Login));
    }

    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        if (!ModelState.IsValid) return View(nameof(Index));

        var user = await service.DeleteUserAsync(id);
        if (user == false) return NotFound();

        return RedirectToAction(nameof(Index));
    }
}