using Greed.Containers;
using Greed.Player;
using Greed.UI;
using UnityEngine;
using UnityEngine.InputSystem;

public class WinScreenPresenter : MonoBehaviour
{
    [SerializeField] private GameObject windowRoot;

    private void Start()
    {
        windowRoot.SetActive(false);
    }

    public void PopUpScreen()
    {
        windowRoot.SetActive(!windowRoot.activeSelf);
    }

}
