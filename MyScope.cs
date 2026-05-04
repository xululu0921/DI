using DIContainer.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DIContainer
{
    public class MyScope
    {
        private readonly MyServiceProvider _provider;

        public Dictionary<Type, object> ScopedInstances { get; } = new();

        public MyScope(MyServiceProvider provider)
        {
            _provider = provider;
        }

        public object GetService(Type serviceType)
        {
            return _provider.GetService(serviceType, this);
        }
    }
}
