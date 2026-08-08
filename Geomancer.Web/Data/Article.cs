namespace Geomancer.Web.Data;

public sealed class Article
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public DateOnly PublishedOn { get; set; }
    public int ReadCount { get; set; }
    public string ImageKind { get; set; } = "taiji";
    public string? ImageUrl { get; set; }
}
