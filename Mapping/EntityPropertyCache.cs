using System;
using System.Collections.Concurrent;
using System.Reflection;

namespace FluentPipelineORM.Mapping
{
    public static class EntityPropertyCache
    {
        private static readonly ConcurrentDictionary<Type, PropertyInfo[]> _cache = new();

        public static PropertyInfo[] GetProperties(Type type)
            => _cache.GetOrAdd(type, t => t.GetProperties(BindingFlags.Public | BindingFlags.Instance));
    }
}
