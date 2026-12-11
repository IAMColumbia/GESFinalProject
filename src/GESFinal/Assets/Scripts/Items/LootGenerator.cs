using System;
using System.Collections.Generic;


//takes a table and returns a List<ItemInstance>.
// https://www.youtube.com/shorts/HEsdTuOt-Vk - candlesan (former wow dev) on loot gen, resource for future refactoring
namespace Greed.Items
{
    public class LootGenerator
    {
        private readonly Random random;

        public LootGenerator(Random random)
        {
            this.random = random ?? throw new ArgumentNullException(nameof(random));
        }

        public List<ItemInstance> Generate(LootTable table)
        {
            if (table == null) throw new ArgumentNullException(nameof(table));

            var results = new List<ItemInstance>();
            if (table.Entries.Count == 0) return results;
            int rolls = random.Next(table.MinRolls, table.MaxRolls + 1); // +1 bc random.next has an exclusive upper bound

            for (int i = 0; i < rolls; i++)
            {
                LootTable.Entry entry = PickWeightedEntry(table);
                if (entry.Item == null)
                    throw new InvalidOperationException($"LootTable '{table.name}' has an entry with no item assigned.");
                int quantity = random.Next(entry.MinQuantity, entry.MaxQuantity + 1);
                AddStacks(results, entry.Item, quantity);
            }

            return results;
        }

        private LootTable.Entry PickWeightedEntry(LootTable table) // walk and subtract
        {
            int totalWeight = 0;
            foreach (LootTable.Entry entry in table.Entries)
                totalWeight += entry.Weight;

            int roll = random.Next(totalWeight);   // 0 .. totalWeight-1

            foreach (LootTable.Entry entry in table.Entries)
            {
                roll -= entry.Weight;
                if (roll < 0) return entry;
            }

            throw new InvalidOperationException("Weighted pick fell through; weights must be positive."); // should be unreachable
        }

        private static void AddStacks(List<ItemInstance> results, ItemDefinition item, int quantity)
        {
            while (quantity > 0)
            {
                int stackSize = Math.Min(quantity, item.MaxStackSize);
                results.Add(new ItemInstance(item, stackSize));
                quantity -= stackSize;
            }
        }


    }
}
