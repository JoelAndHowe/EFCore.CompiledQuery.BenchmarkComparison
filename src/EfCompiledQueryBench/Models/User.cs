namespace EfCompiledQueryBench.Models;

public class User
{
    public int Id { get; set; }
    public required string Forename { get; set; }
    public required string Surname { get; set; }
    public required DateOnly DateOfBirth { get; set; }
}
