using Entity_Convertion_Practice.Models.Concrete;

namespace Entity_Convertion_Practice.Database;

internal class StoreDB
{
    public ICollection<Product> Products = new List<Product>();
    public ICollection<Order> Orders = new List<Order>();
}
