using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MainMenuUI : MonoBehaviour
{
    [Header("Selection Highlights")]
    [SerializeField] private Image blueHighlight;
    [SerializeField] private Image purpleHighlight;
    [SerializeField] private Image redHighlight;
    [SerializeField] private Image yellowHighlight;

    private void Start()
    {
        Time.timeScale = 1f;
        RefreshSelection();
    }

    public void SelectBlue()
    {
        SelectColor(WarriorColor.Blue);
    }

    public void SelectPurple()
    {
        SelectColor(WarriorColor.Purple);
    }

    public void SelectRed()
    {
        SelectColor(WarriorColor.Red);
    }

    public void SelectYellow()
    {
        SelectColor(WarriorColor.Yellow);
    }

   private void SelectColor(WarriorColor color)
    {
        AudioManager.Instance?.PlaySelection();

        GameSettings.SelectColor(color);

        RefreshSelection();
    }

    private void RefreshSelection()
    {
        WarriorColor selected = GameSettings.SelectedColor;

        blueHighlight.enabled =
            selected == WarriorColor.Blue;

        purpleHighlight.enabled =
            selected == WarriorColor.Purple;

        redHighlight.enabled =
            selected == WarriorColor.Red;

        yellowHighlight.enabled =
            selected == WarriorColor.Yellow;
    }

    public void OnPlayClicked()
    {
        AudioManager.Instance?.PlayButtonClick();

        GameSettings.SelectColor(
            GameSettings.SelectedColor
        );

        Time.timeScale = 1f;

        SceneManager.LoadScene("Arena");
    }
    public void OnQuitClicked()
    {
        AudioManager.Instance?.PlayButtonClick();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}