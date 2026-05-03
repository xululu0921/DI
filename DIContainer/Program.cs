using DIContainer;
using DIContainer.IServices;
using DIContainer.Services;

var service = new MyServiceCollection();
service.AddTransient<IUserService, UserService>();
service.AddTransient<OrderService>();

var provider = service.BuildServiceProvider();

var orderService = (OrderService)provider.GetService(typeof(OrderService));
orderService.Run();