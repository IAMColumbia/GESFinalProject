using UnityEngine;
namespace Greed.Items
{
    [CreateAssetMenu(fileName = "ItemDefinition", menuName = "Scriptable Objects/ItemDefinition")]
    /// <summary>
    /// Data definition for an item.
    /// </summary>
    public class ItemDefinition : ScriptableObject
    {
        [SerializeField] private string id;
        [SerializeField] private string displayName;
        [SerializeField] private Sprite icon;
        [SerializeField] private int maxStackSize;
        [SerializeField, TextArea(2, 6)] private string description;

        public string Description => description;
        public string Id => id;
        public string DisplayName => displayName;
        public Sprite Icon => icon;
        public int MaxStackSize => maxStackSize;

        private void OnValidate()
        {
            maxStackSize = Mathf.Max(1, maxStackSize);
        }
    }
}