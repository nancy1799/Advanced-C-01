using System;
using System.Collections.Generic;
using System.Text;

namespace Adv_01
{
    internal class Cache<TKey, TValue> where TKey : notnull

    {
        private Dictionary<TKey, CacheItem> items = new Dictionary<TKey, CacheItem>();

        private class CacheItem
        {
            public TValue Value { get; set; }
            public DateTime Expiration { get; set; }

            public CacheItem(TValue value, int seconds)
            {
                Value = value;
                Expiration = DateTime.UtcNow.AddSeconds(seconds);
            }
        }

        // Add
        public void Add(TKey key, TValue value, int expirationSeconds)
        {
            items[key] = new CacheItem(value, expirationSeconds);
        }

        // Get
        public TValue? Get(TKey key)
        {
            if (Contains(key))
            {
                return items[key].Value;
            }

            return default;
        }

        // Remove
        public void Remove(TKey key)
        {
            items.Remove(key);
        }

        // Contains
        public bool Contains(TKey key)
        {
            if (!items.ContainsKey(key))
            {
                return false;
            }

            if (DateTime.UtcNow >= items[key].Expiration)
            {
                items.Remove(key);
                return false;
            }

            return true;
        }
    }
}

