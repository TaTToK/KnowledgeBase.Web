using KnowledgeBase.Web.Services;
using KnowledgeBase.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace KnowledgeBase.Web.Controllers;

public class ArticleController : Controller
{
    private readonly IArticlesService service;

    public ArticleController(IArticlesService service)
    {
        this.service = service;
    }

    public async Task<IActionResult> Index()
    {
        var articles = await service.GetAllArticlesAsync();

        return View(articles);
    }

    public async Task<IActionResult> Get(int id)
    {
        var article = await service.GetByIdArticleAsync(id);
        if (article == null) return NotFound();

        return View(article);
    }

    public async Task<IActionResult> Create()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(ArticleCreateViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var created = await service.CreateArticleAsync(model);

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var article = await service.GetByIdArticleAsync(id);
        if (article == null) return NotFound();

        return View(article);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, ArticleUpdateViewModel model)
    {
        if (id != model.Id || !ModelState.IsValid) return View(model);

        var article = await service.UpdateArticleAsync(id, model);

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Logout()
    {
        return RedirectToAction(nameof(UserController.Login), "User");
    }

    public async Task<IActionResult> Delete(int id)
    {
        var article = await service.GetByIdArticleAsync(id);
        if (article == null) return NotFound();

        return View();
    }

    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        if (!ModelState.IsValid) return View();

        var deleted = await service.DeleteArticleAsync(id);
        if (deleted == false) return NotFound();

        return RedirectToAction(nameof(Index));
    }
}