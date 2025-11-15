using WebApi.Data;

namespace WebApi.Services;
public class CandidateService : ICandidate
{

    private List<Candidate> _candidates = new List<Candidate>();
    protected readonly SkillService _skillService;
    public CandidateService(SkillService skillService)
    {
        _skillService = skillService;
    }
    public void GetResume()
    {
        
    }
    public void AddSkill(Skill skill)
    {
        if (skill.Id <= 0)
        {
            throw new ArgumentException("Skill ID must be greater than zero.");
        }
        
    }
}