using DIContainer.Enum;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DIContainer
{
    public class MyServiceProvider
    {
        private readonly List<ServiceDescriptor> _descriptors;
        public MyServiceProvider(List<ServiceDescriptor> descriptors)
        {
            _descriptors = descriptors;
        }

        public object GetService(Type serviceType)
        {
            var descriptor = _descriptors.First(d => d.ServiceType == serviceType);

            if (descriptor == null)
                throw new Exception($"Service {serviceType.Name} not registed");

            // Singleton
            if (descriptor.Lifetime == ServiceLifetime.Singleton)
            {
                if(descriptor.ImplementationInstance == null)
                {
                    descriptor.ImplementationInstance = CreateInstance(descriptor);
                }
                return descriptor.ImplementationInstance;
            }

            // Transient / Scoped（Scoped 交给 Scope 处理）
            return CreateInstance(descriptor);
        }
        
        public object CreateInstance(ServiceDescriptor descriptor)
        {
            var implementationType = descriptor.ImplementationType;
            // 找构造函数（默认选参数最多的）
            var constructor = implementationType
                .GetConstructors()
                .OrderByDescending(c => c.GetParameters().Length)
                .First();

            var parameters = constructor.GetParameters();

            if(!parameters.Any())
            {
                return Activator.CreateInstance(implementationType);
            }
            // 递归解析依赖
            var parameterInstances = parameters
                .Select(p => GetService(p.ParameterType))
                .ToArray();

            return Activator.CreateInstance(implementationType, parameterInstances);

        }

        public ServiceDescriptor GetDescriptor(Type serviceType)
        {
            var descriptor = _descriptors.LastOrDefault(x => x.ServiceType == serviceType);  //后注册的覆盖前注册的,所以用 LastOrDefault 更贴近 .NET 的行为。

            if (descriptor == null)
                throw new Exception($"Service {serviceType.Name} not registered");

            return descriptor;
        }


        //public MyScope CreatScope()
        //{
        //    return new MyScope(this);
        //}
    }
}
