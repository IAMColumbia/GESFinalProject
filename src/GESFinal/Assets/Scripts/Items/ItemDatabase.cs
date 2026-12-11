using System.Collections.Generic;
using UnityEngine;
namespace Greed.Items
{
    [CreateAssetMenu(fileName = "ItemDatabase", menuName = "Scriptable Objects/Item Database")]
    /// <summary>
    /// Database of items in the game.
    /// To be used for id-to-defintion lookups by save/load logic.
    /// Note: Every item I make needs to be added to this scriptableobject or it won't survive a save.
    /// </summary>
    public class ItemDatabase : ScriptableObject
    {
        [SerializeField] private List<ItemDefinition> items = new List<ItemDefinition>();

        private Dictionary<string, ItemDefinition> lookup;

        public bool TryGetDefinition(string id, out ItemDefinition definition)
        {
            definition = null;
            if (string.IsNullOrEmpty(id))
            {
                Debug.LogWarning($"ItemDatabase: Invalid id '{id}' for item definition lookup.");
                return false;
            }

            if (lookup == null) { BuildLookup(); }

            return lookup.TryGetValue(id, out definition);
        }

        private void BuildLookup()
        {
            lookup = new Dictionary<string, ItemDefinition>();

            foreach (ItemDefinition item in items)
            {
                if (item == null || string.IsNullOrEmpty(item.Id)) { continue; }

                if (!lookup.TryAdd(item.Id, item))
                {
                    Debug.LogWarning($"Duplicate item id '{item.Id}' in {name}.", this);
                }
            }
        }

        private void OnValidate()
        {
            lookup = null; // rebuild after any Inspector edit
            BuildLookup(); // surfaces duplicate id warnings while working in the Inspector
        }
    }
}