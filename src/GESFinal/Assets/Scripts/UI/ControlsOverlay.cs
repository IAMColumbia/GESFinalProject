using UnityEngine;
using UnityEngine.InputSystem;

namespace Greed.UI
{
    public class ControlsOverlay : MonoBehaviour
    {
        [SerializeField] private GameObject panel;

        private void Start() => panel.SetActive(true); // show on launch

        private void Update()
        {
            if (Keyboard.current.hKey.wasPressedThisFrame) { panel.SetActive(!panel.activeSelf); } // quick route of reading keyboard directly instead of player inputs. temporary.
        }
    }
}