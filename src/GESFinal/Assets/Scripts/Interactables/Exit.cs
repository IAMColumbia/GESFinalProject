using Greed.Interaction;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Greed.Interaction
{
    public class Exit : InteractableUnityObject
    {
        [SerializeField] private string sceneName;

        public override void Interact(GameObject interactor)
        {
            if (string.IsNullOrEmpty(sceneName)) { Debug.LogWarning($"{name} has no scene name set.", this); return; }
            SceneManager.LoadScene(sceneName);
        }
    }
}