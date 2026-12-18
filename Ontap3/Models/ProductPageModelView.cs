namespace Ontap3.Models
{
    public class ProductPageModelView
    {
        public List<Product>? Products { get; set; }
        public string? SearchString { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public string? SortOrder { get; set; }
    }
}
