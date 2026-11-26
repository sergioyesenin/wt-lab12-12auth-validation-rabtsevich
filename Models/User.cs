using System.ComponentModel.DataAnnotations;

namespace wt_lab12_12auth_validation_rabtsevich.Models;

public class User
{
    public int Id { get; set; }

    [Required]
    [StringLength(50)]
    public string Login { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string PasswordHash { get; set; } = string.Empty;
}
