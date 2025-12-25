using System.Net.Http.Json;
using Microsoft.Extensions.Configuration;
using KnowledgeBase.Web.Models;
using System.Text.Json;
using System.Net;
using System.Text;
using Microsoft.AspNetCore.Http.Json;

namespace KnowledgeBase.Web.Services;

public class ArticleService : IArticlesService
{

    private readonly HttpClient httpClient;

    public ArticleService(HttpClient httpClient)
    {
        this.httpClient = httpClient;
    }

    public async Task<List<ArticleViewModel>> GetAllArticlesAsync()
    {
        var response = await httpClient.GetAsync("Article");
        response.EnsureSuccessStatusCode();

        var content = await response.Content.ReadAsStringAsync();
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

        return JsonSerializer.Deserialize<List<ArticleViewModel>>(content, options) ?? new List<ArticleViewModel>();
    }
    public async Task<ArticleViewModel?> GetByIdArticleAsync(int id)
    {
        var response = await httpClient.GetAsync($"Article/{id}");
        if (response.StatusCode == HttpStatusCode.NotFound) return null;
        response.EnsureSuccessStatusCode();

        var content = await response.Content.ReadAsStringAsync();
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

        return JsonSerializer.Deserialize<ArticleViewModel>(content, options)!;
    }

    public async Task<ArticleViewModel> CreateArticleAsync(ArticleCreateViewModel created)
    {
        var jsonModel = JsonSerializer.Serialize(created);

        var content = new StringContent(jsonModel, Encoding.UTF8, "application/json");

        var response = await httpClient.PostAsync("Article", content);
        response.EnsureSuccessStatusCode();

        var responseContent = await response.Content.ReadAsStringAsync();
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

        return JsonSerializer.Deserialize<ArticleViewModel>(responseContent, options)!;
    }

    public async Task<ArticleViewModel?> UpdateArticleAsync(int id, ArticleUpdateViewModel updated)
    {
        var jsonModel = JsonSerializer.Serialize(updated);

        var content = new StringContent(jsonModel, Encoding.UTF8, "application/json");

        var responsePut = await httpClient.PutAsync($"Article/{id}", content);
        if (responsePut.StatusCode == HttpStatusCode.NotFound) return null;
        responsePut.EnsureSuccessStatusCode();

        var responseContent = await responsePut.Content.ReadAsStringAsync();
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

        return JsonSerializer.Deserialize<ArticleViewModel>(responseContent, options)!;
    }

    public async Task<bool> DeleteArticleAsync(int id)
    {
        var response = await httpClient.DeleteAsync($"Article/{id}");
        if (response.StatusCode == HttpStatusCode.NotFound) return false;
        response.EnsureSuccessStatusCode();

        return true;
    }
}