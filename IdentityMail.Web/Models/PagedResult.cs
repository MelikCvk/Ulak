namespace IdentityMail.Web.Models
{
    // PagedResult<T>: Herhangi bir listeyi sayfalanmış şekilde View'a taşımak için
    // kullanılan generic wrapper. Hem veriyi hem de sayfalama bilgisini bir arada tutar.
    public class PagedResult<T>
    {
        public List<T> Items { get; set; } = new();

        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }

        public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);

        public bool HasPrevious => PageNumber > 1;
        public bool HasNext => PageNumber < TotalPages;
    }
}