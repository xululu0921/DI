using DIContainer.Enum;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Formats.Asn1.AsnWriter;

namespace DIContainer
{
    public class MyServiceProvider
    {
        private readonly Dictionary<Type, ServiceDescriptor> _descriptors;

        private readonly Dictionary<Type, object> _singletonInstances = new();

        public MyServiceProvider(IEnumerable<ServiceDescriptor> descriptors)
        {
            _descriptors = descriptors.ToDictionary(x => x.ServiceType);
        }


        public MyScope CreateScope()
        {
            return new MyScope(this);
        }


        public object GetService(Type serviceType, MyScope scope = null)
        {
            if(!_descriptors.ContainsKey(serviceType))
                throw new Exception($"Service {serviceType.Name} not registered");

            var descriptor = _descriptors[serviceType];

            switch (descriptor.Lifetime)
            {
                case ServiceLifetime.Singleton:
                    if (!_singletonInstances.ContainsKey(serviceType))
                    {
                        var instance = CreateInstance(descriptor.ImplementationType, scope);
                        _singletonInstances[serviceType] = instance;
                    }
                    return _singletonInstances[serviceType];
                case ServiceLifetime.Scoped:
                    if (scope == null)
                        throw new Exception("Scoped service must be resolved within a scope");

                    if (!scope.ScopedInstances.ContainsKey(serviceType))
                    {
                        var instance = CreateInstance(descriptor.ImplementationType, scope);
                        scope.ScopedInstances[serviceType] = instance;
                    }
                    return scope.ScopedInstances[serviceType];
                case ServiceLifetime.Transient:
                    return CreateInstance(descriptor.ImplementationType, scope);
                default:
                    throw new Exception("Unknown lifetime");
            }

        }
        
        public object CreateInstance(Type implementationType, MyScope scope)
        {
            var constructor = implementationType.GetConstructors().First();

            var parameters = constructor.GetParameters()
            .Select(p => GetService(p.ParameterType, scope))
            .ToArray();

            return Activator.CreateInstance(implementationType, parameters);
        }

      
    }
}
