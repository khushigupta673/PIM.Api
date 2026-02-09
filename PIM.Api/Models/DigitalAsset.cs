namespace PIM.Api.Models
{
    public class DigitalAsset
    {

        public int AssetId { get; set; }
        public string FileName { get; set; } = "";
        public string FileUrl { get; set; } = "";
        public string FileType { get; set; } = "";
        public string? MimeType { get; set; }
        public int? FileSizeKB { get; set; }
        public DateTime CreatedAt { get; set; }

    }
}
