using System.ComponentModel.DataAnnotations;

namespace APIProject2.Model
{
    public class Products
    {
        [Key]
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public int price { get; set; }
        public int Quantity { get; set; }
    }
}
