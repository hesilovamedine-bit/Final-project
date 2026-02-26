namespace TradenTrials.Models;

public class Skill
{
    public Guid Id {  get; set; }
    public string Name { get; set; }

    public ICollection<UserSkill> UserSkills { get; set; } =
        new List<UserSkill>();
}
