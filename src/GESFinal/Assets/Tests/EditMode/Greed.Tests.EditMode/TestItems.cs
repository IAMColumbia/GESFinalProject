using Greed.Items;
using System.Reflection;
using UnityEngine;

public static class TestItems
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

    public static ItemDatabase MakeDatabase(params ItemDefinition[] definitions)
    {
        var database = ScriptableObject.CreateInstance<ItemDatabase>();
        typeof(ItemDatabase)
            .GetField("items", BindingFlags.Instance | BindingFlags.NonPublic)
            .SetValue(database, new System.Collections.Generic.List<ItemDefinition>(definitions));
        return database;
    }
}