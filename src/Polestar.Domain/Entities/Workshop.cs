namespace Polestar.Domain.Entities;

public sealed class Workshop
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public ICollection<User> Users { get; set; } = new List<User>();
}
