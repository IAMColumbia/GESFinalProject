using Greed.Containers;
using Greed.Items;
using Greed.SaveLoad;
using Greed.Saving;
using UnityEngine;

namespace Greed.Core
{
    public class SceneInstaller : MonoBehaviour
    {
        [SerializeField] private ItemDatabase itemDatabase;
        [SerializeField] private PlayerInventory playerInventory;
        [SerializeField] private Stash stash; // optional, only the hub has one

        private ISaveService saveService;
        private ContainerSaveMapper mapper;
        private ProfileSaveData profile;

        private void Start() // Start, because PlayerInventory creates its container in Awake
        {
            saveService = new JsonFileSaveService();
            mapper = new ContainerSaveMapper(itemDatabase);

            if (!saveService.TryLoad(out profile)) { profile = new ProfileSaveData(); }
            mapper.ApplyTo(playerInventory.Container, profile.inventory);

            if (stash != null) { mapper.ApplyTo(stash.Container, profile.stash); }

            playerInventory.Container.SlotChanged += HandleSlotChanged;
            if (stash != null) { stash.Container.SlotChanged += HandleSlotChanged; }
        }

        private void OnDestroy()
        {
            if (playerInventory != null && playerInventory.Container != null) { playerInventory.Container.SlotChanged -= HandleSlotChanged; }
            if (stash != null) { stash.Container.SlotChanged -= HandleSlotChanged; }
        }

        private void HandleSlotChanged(int index) => Save();

        public void Save()
        {
            profile.inventory = mapper.ToSaveData(playerInventory.Container);
            if (stash != null) { profile.stash = mapper.ToSaveData(stash.Container); }
            saveService.Save(profile);
            Debug.Log($"Saved to {Application.persistentDataPath}");
        }

        [ContextMenu("Save")] private void SaveFromMenu() => Save();
        [ContextMenu("Delete Save File")] private void DeleteFromMenu() => saveService.Delete();
    }
}