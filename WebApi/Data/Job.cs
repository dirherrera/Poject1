

namespace WebApi.Data;

public class Job
{
    public int Id { get; set; }
    public string? Title { get; set; }
    public string? Description { get; set; }
    public string? Company { get; set; }
    public string? Location { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public List<Skill>? RequiredSkills { get; set; }
    public List<String>? Responsibilities { get; set; }
}