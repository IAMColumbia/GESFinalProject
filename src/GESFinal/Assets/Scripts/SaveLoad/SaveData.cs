using System;
using System.Collections.Generic;

namespace Greed.SaveLoad
/// <summary>
/// Save data classes.
/// Fields are public for JsonUtility to serialize/deserialize them.
/// </summary>
{
    [Serializable]
    public class ItemSaveData
    {
        public string itemId;
        public int quantity;
    }

    [Serializable]
    public class SlotSaveData
    {
        public int slot;
        public ItemSaveData item;
    }
    [Serializable]
    public class ContainerSaveData
    {
        public List<SlotSaveData> slots = new List<SlotSaveData>();
    }
    [Serializable]
    public class ProfileSaveData
    {
        public int version = 1; // for if save data format changes in the future
        public ContainerSaveData inventory = new ContainerSaveData();
        public ContainerSaveData stash = new ContainerSaveData();
    }
}