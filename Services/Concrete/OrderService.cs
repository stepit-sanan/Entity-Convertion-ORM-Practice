using Entity_Convertion_Practice.Database;
using Entity_Convertion_Practice.JsonDAL;
using Entity_Convertion_Practice.Models.Concrete;
using Entity_Convertion_Practice.PersistanceModels;
using Entity_Convertion_Practice.Services.Abstract;

namespace Entity_Convertion_Practice.Services.Concrete;

internal class OrderService : IService<Order>
{
    private readonly StoreDB _storeDb;

    private readonly ProductService _productService;
    private readonly JsonDAL<OrderPersModel> _jsonPersDal;
    private ICollection<OrderPersModel> _persOrders;

    public OrderService(StoreDB storeDb, JsonDAL<Order> jsonDal, ProductService productService)
    {
        _storeDb = storeDb;

        _productService = productService;
        _jsonPersDal = new JsonDAL<OrderPersModel>(jsonDal.GetPath());
        _persOrders = new List<OrderPersModel>();
    }

    public void Add(Order item)
    {
        var orderPers = new OrderPersModel()
        {
            ID = item.ID,
            OrderDate = item.OrderDate,
            Quantity = item.Quantity,
            ProductID = item.Product.ID
        };

        _storeDb.Orders.Add(item);
        _persOrders.Add(orderPers);
    }

    public void AddAll(ICollection<Order> items)
    {
        foreach (var item in items)
            Add(item);
        SaveChanges();
    }

    public ICollection<Order> GetAll()
    {
        Load();
        _productService.Load();

        var result = new List<Order>();

        foreach (var item in _persOrders)
        {
            Order order = new Order()
            {
                ID = item.ID,
                OrderDate = item.OrderDate,
                Quantity = item.Quantity,
                Product = _productService.GetProductByID(item.ProductID)
            };

            result.Add(order);
        }

        return result;
    }

    public void SaveChanges() => _jsonPersDal.SaveChanges(_persOrders);
    public void Load() => _persOrders = _jsonPersDal.Load();
}
