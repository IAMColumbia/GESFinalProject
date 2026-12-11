using UnityEngine;
using UnityEngine.UI;

namespace Greed.UI
{
    /// <summary>
    /// Handles visual representation of an item being dragged.
    /// </summary>
    public class DragVisual : MonoBehaviour
    {
        [SerializeField] private Image image;

        private void Awake() => Hide();

        public void Show(Sprite sprite)
        {
            image.sprite = sprite;
            image.enabled = true;
        }

        public void Follow(Vector2 position) => image.transform.position = position;
        public void Hide() => image.enabled = false;
    }
}
