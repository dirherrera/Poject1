
namespace WebApi.Data;

public class Candidate
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? LinkedInProfile { get; set; }
    public String? Description { get; set; }
    public List<Skill>? Skills { get; set; }
    public List<Job>? PreviousJobs { get; set; }
}