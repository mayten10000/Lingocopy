using System;
using System.Collections.Generic;

namespace Lingo.Core
{
    public interface IGameEvent { }

    public static class EventBus
    {
        private static readonly Dictionary<Type, Delegate> _handlers = new();

        public static void Subscribe<T>(Action<T> handler) where T : IGameEvent
        {
            var t = typeof(T);
            _handlers[t] = _handlers.TryGetValue(t, out var existing)
                ? Delegate.Combine(existing, handler)
                : handler;
        }

        public static void Unsubscribe<T>(Action<T> handler) where T : IGameEvent
        {
            var t = typeof(T);
            if (!_handlers.TryGetValue(t, out var existing)) return;
            var remaining = Delegate.Remove(existing, handler);
            if (remaining == null) _handlers.Remove(t);
            else _handlers[t] = remaining;
        }

        public static void Publish<T>(T evt) where T : IGameEvent
        {
            if (_handlers.TryGetValue(typeof(T), out var d) && d is Action<T> typed)
                typed.Invoke(evt);
        }

        public static void Clear() => _handlers.Clear();
    }
}
