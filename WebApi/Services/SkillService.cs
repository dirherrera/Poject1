using WebApi.Data;

namespace WebApi.Services;
public class SkillService : ISkill
{

    protected readonly ICandidate _candidateService;
    private List<Skill> _skills = new List<Skill>();

    public SkillService(ICandidate candidateService)
    {
        _candidateService = candidateService;
    }

    public Skill? FindSkillById(int skillId)
    {
        var skill = _skills.FirstOrDefault(s => s.Id == skillId);
        return skill;
    }
}