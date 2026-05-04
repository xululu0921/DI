using DIContainer.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DIContainer
{
    public class MyServiceCollection
    {
        private readonly List<ServiceDescriptor> _descriptors = new();

        public void AddTransient<TService, TImpl>()
        {
            _descriptors.Add(new ServiceDescriptor
            {
                ServiceType = typeof(TService),
                ImplementationType = typeof(TImpl),
                Lifetime = ServiceLifetime.Transient,
            });
        }

        public void AddSingleton<TService, TImpl>()
        {
            _descriptors.Add(new ServiceDescriptor
            {
                ServiceType = typeof(TService),
                ImplementationType = typeof(TImpl),
                Lifetime = ServiceLifetime.Singleton,
            });
        }

        public void AddTransient<TService>()
        {
            _descriptors.Add(new ServiceDescriptor
            {
                ServiceType = typeof(TService),
                ImplementationType = typeof(TService),
                Lifetime = ServiceLifetime.Transient
            });
        }

        public void AddScoped<TService, TImpl>()
        {
            _descriptors.Add(new ServiceDescriptor
            {
                ServiceType = typeof(TService),
                ImplementationType = typeof(TImpl),
                Lifetime = ServiceLifetime.Scoped,
            });
        }

        public MyServiceProvider BuildServiceProvider()
        {
            return new MyServiceProvider(_descriptors);
        }
    }
}
