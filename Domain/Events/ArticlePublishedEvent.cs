namespace Domain.Events;

public record ArticlePublishedEvent
{
    public Guid ArticleId { get; init; }
    public Guid AgencyId { get; init; }
    public string Title { get; init; } = string.Empty;
    public DateTime PublishedAt { get; init; }
}