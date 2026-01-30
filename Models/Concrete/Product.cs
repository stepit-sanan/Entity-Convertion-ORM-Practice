using Entity_Convertion_Practice.Models.Abstract;

namespace Entity_Convertion_Practice.Models.Concrete;

internal class Product : BaseEntity
{
    public string Name { get; set; }
    public float Price { get; set; }

    public Product() : base() { }

    public Product(string name, float price)
    {
        Name = name;
        Price = price;
    }

    public override string ToString()
    {
        return
            $"Name: {Name}\n" +
            $"Price: {Price}\n";
    }
}
