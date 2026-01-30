using Entity_Convertion_Practice.Models.Abstract;

namespace Entity_Convertion_Practice.Models.Concrete;

internal class Order : BaseEntity
{
    public DateOnly OrderDate { get; set; }
    public int Quantity { get; set; }
    public Product Product { get; set; }

    public Order() : base() { }

    public Order(int quantity, Product product)
    {
        OrderDate = DateOnly.FromDateTime(DateTime.Now);
        Quantity = quantity;
        Product = product;
    }

    public override string ToString()
    {
        return
            $"OrderDate: {OrderDate}\n" +
            $"Quantity: {Quantity}\n" +
            $"Product >>>\n{Product.ToString()}";
    }
}
