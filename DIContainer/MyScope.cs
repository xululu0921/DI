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
        private readonly MyServiceProvider _root;
        private readonly Dictionary<Type, object> _scopedInstances = new();

        public MyScope(MyServiceProvider root)
        {
            _root = root;
        }

        public object GetService(Type type)
        {
            var descriptor = _root.GetDescriptor(type);

            if (descriptor.Lifetime == ServiceLifetime.Scoped)
            {
                if (!_scopedInstances.ContainsKey(type))
                {
                    _scopedInstances[type] = _root.CreateInstance(descriptor);
                }
                return _scopedInstances[type];
            }

            return _root.GetService(type);
        }
    }
}
