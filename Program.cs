using DIContainer;
using DIContainer.IServices;
using DIContainer.Services;

var service = new MyServiceCollection();
service.AddTransient<IUserService, UserService>();
service.AddScoped<OrderService, OrderService>();
service.AddTransient<OrderService2>();

var provider = service.BuildServiceProvider();

var scope1 = provider.CreateScope();
var scope2 = provider.CreateScope();


var order1 = (OrderService)scope1.GetService(typeof(OrderService));
var order2 = (OrderService)scope1.GetService(typeof(OrderService));
var order3 = (OrderService)scope2.GetService(typeof(OrderService));

Console.WriteLine(order1 == order2); // True（同scope）
Console.WriteLine(order1 == order3); // False（不同scope）

var order4 = (OrderService2)provider.GetService(typeof(OrderService2));
order4.Run();