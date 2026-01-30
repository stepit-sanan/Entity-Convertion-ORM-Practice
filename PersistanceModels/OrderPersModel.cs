using Entity_Convertion_Practice.Models.Abstract;
namespace Entity_Convertion_Practice.PersistanceModels;

internal class OrderPersModel : BaseEntity
{
    public DateOnly OrderDate { get; set; }
    public int Quantity { get; set; }
    public Guid ProductID { get; set; }

    public OrderPersModel() : base() { }

    public OrderPersModel(DateOnly orderDate, int quantity, Guid productId)
    {
        OrderDate = orderDate;
        Quantity = quantity;
        ProductID = productId;
    }
}
