namespace btbuoi4.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }
        public string Image { get; set; }
        public int CategoryId { get; set; }

        // Thêm dòng này để liên kết với bảng Category
        public virtual Category? Category { get; set; }
    }
}