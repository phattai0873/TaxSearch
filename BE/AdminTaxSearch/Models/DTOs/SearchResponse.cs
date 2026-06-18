namespace AdminTaxSearch.Models.DTOs
{
    public class SearchResponse
    {
        public string Input { get; set; } = string.Empty;
        public bool Found { get; set; }
        public string Timestamp { get; set; } = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        public string? Error { get; set; }
        public string? Note { get; set; }
        public string? Message { get; set; } // Thông báo cho người dùng
        public object? Data { get; set; }
        public string Source { get; set; } = "db"; // db hoặc scrape
        public string? ScrapeMethod { get; set; } // fastscrape hoặc playwright (chỉ có khi source = scrape)
    }
}
