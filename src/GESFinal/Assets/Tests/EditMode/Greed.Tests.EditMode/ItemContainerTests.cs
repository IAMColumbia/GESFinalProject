using Greed.Containers;
using Greed.Items;
using NUnit.Framework;
// test for item container logic bc item bugs would be the worst to have in a loot based game
// future test implementations will be written
public class ItemContainerTests
{
    private ItemDefinition potion;

    [SetUp]   // runs before every test, so each starts fresh
    public void SetUp() => potion = TestItems.Make("potion", 10);

    [Test]
    public void Add_ToPartialStack_MergesAndReturnsNull()
    {
        var container = new ItemContainer(3);
        container.Add(new ItemInstance(potion, 4));

        ItemInstance leftover = container.Add(new ItemInstance(potion, 3));

        Assert.IsNull(leftover);
        Assert.AreEqual(7, container.GetItemAt(0).Quantity);
        Assert.IsNull(container.GetItemAt(1));
    }
}