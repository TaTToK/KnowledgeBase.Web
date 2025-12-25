using System.ComponentModel.DataAnnotations;

namespace KnowledgeBase.Web.Models;

public class UserRegisterViewModel
{
    [Required]
    public string Email { get; set; } = null!;
    [Required]
    public string UserName { get; set; } = null!;
    [Required]
    public string PasswordHash { get; set; } = null!;
}