using System;
using System.Collections.Generic;

namespace VenetoDigital.UI
{

    public class SimpleCache<T>
    {
        private readonly Dictionary<string, CacheItem<T>> _cache = new Dictionary<string, CacheItem<T>>();
        private readonly TimeSpan _expiration;

        public SimpleCache(TimeSpan expiration)
        {
            _expiration = expiration;
        }

        public void Add(string key, T value)
        {
            var cacheItem = new CacheItem<T>(value, DateTime.Now.Add(_expiration));
            _cache[key] = cacheItem;
        }

        public T Get(string key)
        {
            if (_cache.TryGetValue(key, out CacheItem<T> cacheItem))
            {
                if (cacheItem.Expiration > DateTime.Now)
                {
                    return cacheItem.Value;
                }
                else
                {
                    _cache.Remove(key);
                }
            }
            return default(T);
        }

        private class CacheItem<TValue>
        {
            public TValue Value { get; }
            public DateTime Expiration { get; }

            public CacheItem(TValue value, DateTime expiration)
            {
                Value = value;
                Expiration = expiration;
            }
        }
    }
}
