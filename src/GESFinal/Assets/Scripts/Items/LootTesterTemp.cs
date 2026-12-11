using Greed.Items;
using UnityEngine;

public class LootTesterTemp : MonoBehaviour
{
    [SerializeField] private LootTable table;
    [SerializeField, Min(1)] private int rollCount = 5;

    [ContextMenu("Roll Loot")]
    private void RollLoot()
    {
        if (table == null)
        {
            Debug.LogError("Assign a LootTable first.", this);
            return;
        }

        var generator = new LootGenerator(new System.Random());

        for (int i = 0; i < rollCount; i++)
        {
            Debug.Log($"--- Roll {i + 1} ---");
            foreach (ItemInstance item in generator.Generate(table))
                Debug.Log($"{item.Definition.DisplayName} x{item.Quantity}");
        }
    }
}