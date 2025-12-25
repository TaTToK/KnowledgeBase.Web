using System.ComponentModel.DataAnnotations;

namespace KnowledgeBase.Web.Models;

public class ArticleViewModel
{
    public int Id { get; set; }
    [Required]
    public string Title { get; set; } = null!;
    [Required]
    public string Content { get; set; } = null!;
}