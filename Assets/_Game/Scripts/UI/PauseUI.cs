using UnityEngine;

public class PauseUI : MonoBehaviour
{
    [SerializeField] private GameObject overlay;

    private GameManager gameManager;

    private void Awake()
    {
        overlay.SetActive(false);
    }

    private void Start()
    {
        gameManager = GameManager.Instance;

        if (gameManager == null)
        {
            Debug.LogError("GameManager not found.");
            return;
        }

        gameManager.OnGameStateChanged += HandleGameStateChanged;

        HandleGameStateChanged(gameManager.CurrentState);
    }

    private void HandleGameStateChanged(GameState state)
    {
        overlay.SetActive(state == GameState.Paused);
    }

    public void OnResumeClicked()
    {
        gameManager?.ResumeGame();
    }

    public void OnRestartClicked()
    {
        gameManager?.RestartGame();
    }

    private void OnDestroy()
    {
        if (gameManager != null)
            gameManager.OnGameStateChanged -= HandleGameStateChanged;
    }

    public void OnMainMenuClicked()
    {
        gameManager?.ReturnToMainMenu();
    }
}
