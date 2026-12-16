using System;
using System.Collections.Generic;
using UnityEngine;

namespace StackPop
{
    public class ComponentPool<T> where T : Component
    {
        private readonly Stack<T> _available = new Stack<T>();
        private readonly Func<T> _factory;
        private readonly Transform _parent;

        public ComponentPool(Func<T> factory, Transform parent, int initialCapacity = 0)
        {
            _factory = factory ?? throw new ArgumentNullException(nameof(factory));
            _parent = parent;
            Prewarm(initialCapacity);
        }

        public int AvailableCount => _available.Count;

        public void Prewarm(int count)
        {
            for (int i = 0; i < count; i++)
            {
                T item = CreateItem();
                item.gameObject.SetActive(false);
                _available.Push(item);
            }
        }

        public T Get()
        {
            T item = _available.Count > 0 ? _available.Pop() : CreateItem();
            item.gameObject.SetActive(true);
            return item;
        }

        public void Release(T item)
        {
            if (item == null) return;
            item.gameObject.SetActive(false);
            if (_parent != null)
            {
                item.transform.SetParent(_parent, false);
            }
            _available.Push(item);
        }

        private T CreateItem()
        {
            T item = _factory();
            if (_parent != null)
            {
                item.transform.SetParent(_parent, false);
            }
            return item;
        }
    }
}
