using Microsoft.AspNetCore.Identity;

namespace TradenTrials.Models;

public class User   : IdentityUser
{
    public string FullName { get; set; }
    public string Biography { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    public ICollection<UserSkill> UserSkills { get; set; } = 
        new List<UserSkill>();
}
