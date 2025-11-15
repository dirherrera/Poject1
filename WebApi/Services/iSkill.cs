using WebApi.Data;

namespace WebApi.Services;

public interface ISkill
{
    Skill? FindSkillById(int skillId);
}