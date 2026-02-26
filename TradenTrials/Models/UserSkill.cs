namespace TradenTrials.Models;

public class UserSkill
{
    public Guid Id { get; set; }
    public string UserId {  get; set; } // Foreign Key
    public User User { get; set; } // Navigation Property
    public Guid SkillId { get; set; }
    public Skill Skill { get; set; } 

}
