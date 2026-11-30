using UnityEngine;

public class PauseUi : MonoBehaviour
{
    [SerializeField] private UiManager uiManager;

    public void OnPause()
    {
        UiGameManager.Instance?.ChangeState(new PauseState());
    }

    public void OnContinue()
    {
        UiGameManager.Instance?.ChangeState(new PlayState());
    }

    public void OnMainMenu()
    {
        Time.timeScale = 1f;
        UiGameManager.Instance?.ChangeState(new MainMenuState());
    }
}