namespace Geomancer.Web.Data;

public sealed class ArticleCategory
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int ArticleCount { get; set; }
}
