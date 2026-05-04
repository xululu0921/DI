using DIContainer.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DIContainer
{
    /// <summary>
    /// 注册信息
    /// </summary>
    public class ServiceDescriptor
    {
        public Type ServiceType {  get; set; }
        public Type ImplementationType { get; set; }
        public ServiceLifetime Lifetime { get; set; }

        public object ImplementationInstance {  get; set; }   //单例缓存， Singleton用

        //public ServiceDescriptor(Type serviceType, Type implementationType, ServiceLifetime lifetime)
        //{
        //    ServiceType = serviceType;
        //    ImplementationType = implementationType;
        //    Lifetime = lifetime;
        //}
    }
}
