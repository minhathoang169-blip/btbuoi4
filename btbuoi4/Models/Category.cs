namespace btbuoi4.Models
{
    public class Category
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public List<Book> Books { get; set; } // Quan hệ 1-nhiều
    }
}