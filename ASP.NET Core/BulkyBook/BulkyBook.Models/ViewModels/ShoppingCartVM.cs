namespace BulkyBook.Models.ViewModels
{
    public class ShoppingCartVM
    {
        public required IEnumerable<ShoppingCart> ShoppingCartList { get; set; }
        public required OrderHeader OrderHeader { get; set; }
    }
}
