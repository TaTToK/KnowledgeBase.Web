using System.ComponentModel.DataAnnotations;

namespace KnowledgeBase.Web.Models;

public class UserViewModel
{
    public int Id { get; set; }
    [Required]
    public string Email { get; set; } = null!;
    [Required]
    public string UserName { get; set; } = null!;
    [Required]
    public string Role { get; set; } = "User";
    public DateTime CreateAt { get; set; }
}