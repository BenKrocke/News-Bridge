namespace Domain;

public record Article
{
    public Guid Id { get; init; }
    public Guid AgencyId { get; init; }
    public string Title { get; init; } = string.Empty;
    public string Body { get; init; } =  string.Empty;
    public DateTime PublishedAt { get; init; }
}