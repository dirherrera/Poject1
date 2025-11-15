using WebApi.Data;

namespace WebApi.Services;
public interface ICandidate
{
    void GetResume();
    void AddSkill(Skill skill);
}
