namespace NewsPortal.Models;

public class Article
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Slug { get; set; } = "";
    public string Excerpt { get; set; } = "";
    public string Body { get; set; } = "";
    public string Category { get; set; } = "";
    public string Author { get; set; } = "";
    public string ImageUrl { get; set; } = "/images/placeholder.jpg";
    public bool IsBreaking { get; set; }
    public bool IsFeatured { get; set; }
    public int ViewCount { get; set; }
    public DateTime PublishedAt { get; set; } = DateTime.UtcNow;
}
