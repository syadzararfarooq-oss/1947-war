using System;
using System.Collections.Generic;
using UnityEngine;
using War1947.Economy;

namespace War1947.Buildings
{
    /// <summary>Single-building FIFO production queue. Produced prefabs must be configured in the Inspector.</summary>
    [DisallowMultipleComponent]
    public sealed class ProductionQueue : MonoBehaviour
    {
        [Serializable]
        public sealed class Product
        {
            public string displayName = "Infantry";
            public GameObject prefab;
            [Min(0)] public int cost = 100;
            [Min(0.1f)] public float buildSeconds = 5f;
        }

        [SerializeField] private ResourceBank resourceBank;
        [SerializeField] private Transform spawnPoint;
        [SerializeField] private List<Product> products = new List<Product>();
        [SerializeField, Min(1)] private int queueLimit = 5;
        private readonly Queue<Product> queue = new Queue<Product>();
        private Product activeProduct;
        private float remainingSeconds;

        public int QueueCount => queue.Count + (activeProduct == null ? 0 : 1);
        public string ActiveProductName => activeProduct == null ? string.Empty : activeProduct.displayName;
        public float Progress => activeProduct == null ? 0f : 1f - Mathf.Clamp01(remainingSeconds / activeProduct.buildSeconds);

        public bool Enqueue(int productIndex)
        {
            if (resourceBank == null || productIndex < 0 || productIndex >= products.Count || QueueCount >= queueLimit)
                return false;

            Product product = products[productIndex];
            if (product == null || product.prefab == null || product.cost < 0 || !resourceBank.TrySpend(product.cost))
                return false;

            queue.Enqueue(product);
            StartNextIfIdle();
            return true;
        }

        public bool CancelLastQueued()
        {
            if (queue.Count == 0) return false;
            Product[] items = queue.ToArray();
            Product cancelled = items[items.Length - 1];
            queue.Clear();
            for (int i = 0; i < items.Length - 1; i++) queue.Enqueue(items[i]);
            if (resourceBank != null) resourceBank.Add(cancelled.cost);
            return true;
        }

        private void Update()
        {
            if (activeProduct == null) { StartNextIfIdle(); return; }
            remainingSeconds -= Time.deltaTime;
            if (remainingSeconds <= 0f)
            {
                Vector3 position = spawnPoint == null ? transform.position + transform.forward * 2f : spawnPoint.position;
                Quaternion rotation = spawnPoint == null ? transform.rotation : spawnPoint.rotation;
                Instantiate(activeProduct.prefab, position, rotation);
                activeProduct = null;
                StartNextIfIdle();
            }
        }

        private void StartNextIfIdle()
        {
            if (activeProduct != null || queue.Count == 0) return;
            activeProduct = queue.Dequeue();
            remainingSeconds = Mathf.Max(0.1f, activeProduct.buildSeconds);
        }
    }
}