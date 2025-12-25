using System.ComponentModel.DataAnnotations;

namespace KnowledgeBase.Web.Models;

public class UserLoginViewModel
{
    [Required]
    public string Email { get; set; } = null!;
    [Required]
    public string PasswordHash { get; set; } = null!;
}