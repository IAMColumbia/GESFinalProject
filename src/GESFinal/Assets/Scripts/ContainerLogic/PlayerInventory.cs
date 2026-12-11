using Greed.Interaction;
using Greed.Player;
using System;
using UnityEngine;

namespace Greed.Containers
{
    public class PlayerInventory : MonoBehaviour
    {
        [SerializeField, Min(1)] private int capacity = 12;
        public ItemContainer Container { get; private set; }

        private void Awake() => Container = new ItemContainer(capacity);
    }
}