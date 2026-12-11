using System;
using System.Collections.Generic;
using UnityEngine;





// takes a list of entries (item definition, weight, min quantity, max quantity)
// and how many rolls to make (min and max).

namespace Greed.Items
{
    [CreateAssetMenu(fileName = "LootTable", menuName = "Scriptable Objects/LootTable")]
    public class LootTable : ScriptableObject
    {
        [Serializable]
        public class Entry
        {
            [SerializeField] private ItemDefinition item;
            [SerializeField, Min(1)] private int weight = 1;
            [SerializeField, Min(1)] private int minQuantity = 1;
            [SerializeField, Min(1)] private int maxQuantity = 1;

            public ItemDefinition Item => item;
            public int Weight => weight;
            public int MinQuantity => minQuantity;
            public int MaxQuantity => maxQuantity;

            internal void Validate()
            {
                // maxQuantity >= minQuantity
                maxQuantity = Mathf.Max(minQuantity, maxQuantity);
            }
        }

        [SerializeField] private List<Entry> entries = new List<Entry>();
        [SerializeField, Min(1)] private int minRolls = 1;
        [SerializeField, Min(1)] private int maxRolls = 3;

        public IReadOnlyList<Entry> Entries => entries;
        public int MinRolls => minRolls;
        public int MaxRolls => maxRolls;

        private void OnValidate()
        {
            maxRolls = Mathf.Max(minRolls, maxRolls); // ensures that maxrolls is going to be greater than or equal to minrolls
            foreach (Entry entry in entries)
            {
                entry.Validate();
            }
        }
    }
}