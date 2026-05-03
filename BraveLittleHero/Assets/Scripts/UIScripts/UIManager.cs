using UnityEngine;

public class UIManager : MonoBehaviour
{
    [SerializeField] private CanvasGroup menuBar;
    private bool isMenuActive;

    [SerializeField] private CanvasGroup statsMenu;
    [SerializeField] private CanvasGroup questsMenu;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            ToggleMainMenu();
        }
    }

    public void ToggleMainMenu()
    {
        isMenuActive = !isMenuActive;

        Time.timeScale = isMenuActive ? 0f : 1f;

        SetMenuState(menuBar, isMenuActive);

        if (!isMenuActive)
        {
            SetMenuState(statsMenu, false);
            SetMenuState(questsMenu, false);
        }
    }

    public void ContinueGame()
    {
        if (isMenuActive)
        {
            ToggleMainMenu();
        }
    }

    public void ExitGame()
    {
        Debug.Log("Kilépés a játékból...");

        Application.Quit();


    }

    public void ToggleMenu(CanvasGroup target)
    {
        SetMenuState(menuBar, false);
        SetMenuState(statsMenu, false);
        SetMenuState(questsMenu, false);

        SetMenuState(target, true);

    }

    private void SetMenuState(CanvasGroup group, bool isActive)
    {
        if (group == null || group.Equals(null)) return;

        group.alpha = isActive ? 1 : 0;
        group.interactable = isActive;
        group.blocksRaycasts = isActive;
    }


}
