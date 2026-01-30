using Entity_Convertion_Practice.Database;
using Entity_Convertion_Practice.JsonDAL;
using Entity_Convertion_Practice.Models.Concrete;
using Entity_Convertion_Practice.Services.Abstract;

namespace Entity_Convertion_Practice.Services.Concrete;

internal class ProductService : IService<Product>
{
    private readonly StoreDB _storeDb;
    private readonly JsonDAL<Product> _jsonDal;

    public ProductService(StoreDB storeDb, JsonDAL<Product> jsonDal)
    {
        _storeDb = storeDb;
        _jsonDal = jsonDal;
    }

    public void Add(Product item) => _storeDb.Products.Add(item);

    public void AddAll(ICollection<Product> items)
    {
        foreach (var item in items) Add(item);
        SaveChanges();
    }

    public ICollection<Product> GetAll()
    {
        Load();
        return _storeDb.Products;
    }

    public Product GetProductByID(Guid id)
    {
        foreach (var item in _storeDb.Products)
            if (item.ID == id) return item;
        return null;
    }

    public void SaveChanges() => _jsonDal.SaveChanges(_storeDb.Products);
    public void Load() => _storeDb.Products = _jsonDal.Load();
}
