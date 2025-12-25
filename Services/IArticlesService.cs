using KnowledgeBase.Web.Models;

namespace KnowledgeBase.Web.Services;

public interface IArticlesService
{
    Task <List<ArticleViewModel>> GetAllArticlesAsync();
    Task <ArticleViewModel?> GetByIdArticleAsync(int id);
    Task <ArticleViewModel> CreateArticleAsync(ArticleCreateViewModel created);
    Task <ArticleViewModel?> UpdateArticleAsync(int id, ArticleUpdateViewModel updated);
    Task <bool> DeleteArticleAsync(int id);
}