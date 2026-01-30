using Entity_Convertion_Practice.Database;
using Entity_Convertion_Practice.JsonDAL;
using Entity_Convertion_Practice.Models.Concrete;
using Entity_Convertion_Practice.Services.Concrete;

StoreDB db = new StoreDB();
var dal = new JsonDAL<Product>("products.json");
var dal2 = new JsonDAL<Order>("orders.json");
var service = new ProductService(db, dal);
var service2 = new OrderService(db, dal2, service);

//var prod1 = new Product("Cola", 5);
//var prod2 = new Product("Fanta", 6);
//var prod3 = new Product("RC Car", 10);
//var prod4 = new Product("RC Bus", 11);
//var products = new List<Product>() { prod1, prod2, prod3, prod4 };

//service.AddAll(products);

//var order1 = new Order(10, prod1);
//var order2 = new Order(15, prod2);
//var order3 = new Order(20, prod3);
//var orders = new List<Order>() { order1, order2, order3 };

//service2.AddAll(orders);

////////////////////////////////////////////////////

foreach (var item in service2.GetAll())
    Console.WriteLine(item.ToString());


