using Greed.Items;
using System.Reflection;
using UnityEngine;
// helper class for tester
public static class TestHelper
{
    public static ItemDefinition Make(string id, int maxStack)
    {
        var def = ScriptableObject.CreateInstance<ItemDefinition>();
        Set(def, "id", id);
        Set(def, "maxStackSize", maxStack);
        return def;
    }

    private static void Set(ItemDefinition def, string field, object value) =>
        typeof(ItemDefinition)
            .GetField(field, BindingFlags.Instance | BindingFlags.NonPublic)
            .SetValue(def, value);

}