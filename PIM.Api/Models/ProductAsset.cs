namespace PIM.Api.Models
{
    public class ProductAsset
    {

        public int ProductId { get; set; }
        public int AssetId { get; set; }
        public bool IsPrimary { get; set; }
        public int SortOrder { get; set; }

    }
}
