namespace CvSite.Service.DTOs
{
    public class SearchResultDto
    {
        public string Name { get; set; } = "";
        public string Owner { get; set; } = "";
        public string? Description { get; set; }
        public string? Language { get; set; }
        public int Stars { get; set; }
        public string HtmlUrl { get; set; } = "";
    }
}
