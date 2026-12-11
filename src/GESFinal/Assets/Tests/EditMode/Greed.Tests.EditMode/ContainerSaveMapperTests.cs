using Greed.Containers;
using Greed.Items;
using Greed.SaveLoad;
using NUnit.Framework;
using UnityEngine;

public class ContainerSaveMapperTests
{
    private ItemDefinition potion, sword;
    private ContainerSaveMapper mapper;

    [SetUp]
    public void SetUp()
    {
        potion = TestItems.Make("potion", 10);
        sword = TestItems.Make("sword", 1);
        mapper = new ContainerSaveMapper(TestItems.MakeDatabase(potion, sword));
    }

    [Test]
    public void RoundTrip_ThroughJson_PreservesContents()
    {
        var original = new ItemContainer(6);
        original.TrySetAt(1, new ItemInstance(potion, 7));
        original.TrySetAt(4, new ItemInstance(sword, 1));

        string json = JsonUtility.ToJson(mapper.ToSaveData(original));
        ContainerSaveData loaded = JsonUtility.FromJson<ContainerSaveData>(json);

        var restored = new ItemContainer(6);
        mapper.ApplyTo(restored, loaded);

        for (int i = 0; i < 6; i++)
        {
            ItemInstance a = original.GetItemAt(i);
            ItemInstance b = restored.GetItemAt(i);

            if (a == null) { Assert.IsNull(b); continue; }

            Assert.AreSame(a.Definition, b.Definition);
            Assert.AreEqual(a.Quantity, b.Quantity);
        }
    }

    [Test]
    public void ApplyTo_UnknownId_SkipsItAndLoadsTheRest()
    {
        var data = new ContainerSaveData();
        data.slots.Add(new SlotSaveData { slot = 0, item = new ItemSaveData { itemId = "deleted_item", quantity = 1 } });
        data.slots.Add(new SlotSaveData { slot = 1, item = new ItemSaveData { itemId = "potion", quantity = 3 } });

        var container = new ItemContainer(4);

        Assert.DoesNotThrow(() => mapper.ApplyTo(container, data));
        Assert.IsNull(container.GetItemAt(0));
        Assert.AreEqual(3, container.GetItemAt(1).Quantity);
    }
}