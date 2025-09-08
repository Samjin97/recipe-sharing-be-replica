using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecipeHub.Application.Store
{
    public class InMemoryStore : IStore
    {
        private readonly Dictionary<string, (string Value, DateTime Expiry)> _store = new();

        public Task SetAsync(string key, string value, TimeSpan expiry)
        {
            _store[key] = (value, DateTime.UtcNow.Add(expiry));
            return Task.CompletedTask;
        }

        public Task<string?> GetAsync(string key)
        {
            if (_store.TryGetValue(key, out var entry) && entry.Expiry > DateTime.UtcNow)
            {
                return Task.FromResult<string?>(entry.Value);
            }
            return Task.FromResult<string?>(null);
        }

        public Task DeleteAsync(string key)
        {
            _store.Remove(key);
            return Task.CompletedTask;
        }
    }

}
