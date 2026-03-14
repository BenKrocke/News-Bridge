namespace NewsIngestionService.Requests;

public record ArticleRequest
{
    public Guid AgencyId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Body { get; set; } =  string.Empty;
}
